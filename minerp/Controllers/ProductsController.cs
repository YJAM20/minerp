using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniERP.DTO;
using MiniERP.Infrastructure;
using MiniERP.ViewModels;
using MiniERP.Services;

namespace MiniERP.Controllers;

[Authorize(Policy = Policies.RequireConfirmedAndActive)]
public sealed class ProductsController : Controller
{
    private readonly IInventoryService _svc;
    public ProductsController(IInventoryService svc) => _svc = svc;

    public async Task<IActionResult> Index(int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _svc.ListProductsAsync(page, pageSize, ct);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create() => View(new ProductCreateVm());

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);
        var dto = new ProductCreateDto
        {
            Code = vm.Code,
            Name = vm.Name,
            Description = vm.Description,
            Price = vm.Price,
            Cost = vm.Cost,
            InitialStock = vm.InitialStock
        };
        await _svc.CreateProductAsync(dto, ct);
        TempData["Success"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        var p = await _svc.GetProductAsync(id, ct);
        return View(new ProductEditVm
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            IsActive = p.IsActive,
            RowVersion = p.RowVersion
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ProductEditVm vm, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(vm);
        var dto = new ProductUpdateDto
        {
            Name = vm.Name,
            Description = vm.Description,
            Price = vm.Price,
            Cost = vm.Cost,
            IsActive = vm.IsActive,
            RowVersion = vm.RowVersion
        };
        await _svc.UpdateProductAsync(vm.Id, dto, ct);
        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }
}
