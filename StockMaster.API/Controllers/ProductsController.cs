using StockMaster.API.Data;
using StockMaster.API.Models;
using StockMaster.API.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace StockMaster.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(AppDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // CREATE PRODUCT
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDto dto)
        {
            _logger.LogInformation("Creating product: {ProductName}", dto.ProductName);

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for product creation");
                    return BadRequest(ModelState);
                }

                // Check if product code already exists
                var exists = await _context.Products.AnyAsync(p => p.ProductCode == dto.ProductCode);
                if (exists)
                {
                    _logger.LogWarning("Product code already exists: {ProductCode}", dto.ProductCode);
                    return Conflict(new { message = $"Product with code '{dto.ProductCode}' already exists" });
                }

                var product = new Product
                {
                    ProductName = dto.ProductName,
                    ProductCode = dto.ProductCode,
                    Active = true,
                    TotalStock = 0,
                    CreatedDate = DateTimeOffset.Now,
                    UpdatedDate = DateTimeOffset.Now
                };

                foreach (var v in dto.Variants)
                {
                    var variant = new ProductVariant
                    {
                        VariantName = v.Name
                    };

                    foreach (var opt in v.Options)
                    {
                        variant.Options.Add(new VariantOption
                        {
                            OptionValue = opt,
                            Stock = 0
                        });
                    }

                    product.Variants.Add(variant);
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Product created successfully: {ProductId}", product.Id);
                return CreatedAtAction(nameof(GetAllProducts), new { id = product.Id }, new
                {
                    message = "Product created successfully",
                    productId = product.Id
                });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error while creating product");
                return StatusCode(500, new { message = "Database error occurred", error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while creating product");
                return StatusCode(500, new { message = "An unexpected error occurred", error = ex.Message });
            }
        }

        // LIST PRODUCTS WITH PAGINATION
        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            _logger.LogInformation("Fetching products - Page: {Page}, PageSize: {PageSize}", page, pageSize);

            try
            {
                var totalCount = await _context.Products.CountAsync();

                var products = await _context.Products
                    .Include(p => p.Variants)
                        .ThenInclude(v => v.Options)
                    .OrderByDescending(p => p.CreatedDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new ProductViewDto
                    {
                        Id = p.Id,
                        ProductCode = p.ProductCode,
                        ProductName = p.ProductName,
                        TotalStock = p.TotalStock,
                        Active = p.Active,
                        Variants = p.Variants.Select(v => new VariantViewDto
                        {
                            Id = v.Id,
                            VariantName = v.VariantName,
                            Options = v.Options.Select(o => new OptionViewDto
                            {
                                Id = o.Id,
                                OptionValue = o.OptionValue,
                                Stock = o.Stock
                            }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

                _logger.LogInformation("Successfully fetched {Count} products", products.Count);

                return Ok(new
                {
                    data = products,
                    currentPage = page,
                    pageSize = pageSize,
                    totalCount = totalCount,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                return StatusCode(500, new { message = "Error retrieving products", error = ex.Message });
            }
        }

        // ADD STOCK (PURCHASE)
        [HttpPost("add-stock")]
        public async Task<IActionResult> AddStock([FromBody] AddStockDto dto)
        {
            _logger.LogInformation("Adding stock - OptionId: {OptionId}, Quantity: {Quantity}", dto.OptionId, dto.Quantity);

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for add stock");
                    return BadRequest(ModelState);
                }

                var option = await _context.VariantOptions
                    .Include(o => o.ProductVariant)
                    .FirstOrDefaultAsync(x => x.Id == dto.OptionId);

                if (option == null)
                {
                    _logger.LogWarning("Variant option not found: {OptionId}", dto.OptionId);
                    return NotFound(new { message = "Variant option not found" });
                }

                option.Stock += dto.Quantity;

                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == option.ProductVariant.ProductId);

                if (product != null)
                {
                    product.TotalStock += dto.Quantity;
                    product.UpdatedDate = DateTimeOffset.Now;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Stock added successfully - New stock: {NewStock}", option.Stock);

                return Ok(new
                {
                    message = "Stock added successfully",
                    optionId = option.Id,
                    newStock = option.Stock
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding stock");
                return StatusCode(500, new { message = "An error occurred while adding stock", error = ex.Message });
            }
        }

        // REMOVE STOCK (SALE)
        [HttpPost("remove-stock")]
        public async Task<IActionResult> RemoveStock([FromBody] RemoveStockDto dto)
        {
            _logger.LogInformation("Removing stock - OptionId: {OptionId}, Quantity: {Quantity}", dto.OptionId, dto.Quantity);

            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for remove stock");
                    return BadRequest(ModelState);
                }

                var option = await _context.VariantOptions
                    .Include(o => o.ProductVariant)
                    .FirstOrDefaultAsync(x => x.Id == dto.OptionId);

                if (option == null)
                {
                    _logger.LogWarning("Variant option not found: {OptionId}", dto.OptionId);
                    return NotFound(new { message = "Variant option not found" });
                }

                if (option.Stock < dto.Quantity)
                {
                    _logger.LogWarning("Insufficient stock - Available: {Available}, Requested: {Requested}",
                        option.Stock, dto.Quantity);
                    return BadRequest(new
                    {
                        message = "Not enough stock available",
                        availableStock = option.Stock,
                        requestedQuantity = dto.Quantity
                    });
                }

                option.Stock -= dto.Quantity;

                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == option.ProductVariant.ProductId);

                if (product != null)
                {
                    product.TotalStock -= dto.Quantity;
                    product.UpdatedDate = DateTimeOffset.Now;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Stock removed successfully - Remaining stock: {RemainingStock}", option.Stock);

                return Ok(new
                {
                    message = "Stock removed successfully",
                    optionId = option.Id,
                    remainingStock = option.Stock
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing stock");
                return StatusCode(500, new { message = "An error occurred while removing stock", error = ex.Message });
            }
        }
    }
}