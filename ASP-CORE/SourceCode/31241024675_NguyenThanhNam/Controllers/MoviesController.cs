using System.Text;
using _31241024675_NguyenThanhNam.Services;
using _31241024675_NguyenThanhNam.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241024675_NguyenThanhNam.Data;
using _31241024675_NguyenThanhNam.Models;

namespace _31241024675_NguyenThanhNam.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public MoviesController(
        ApplicationDbContext context,
        IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    private void LoadGenres(int? selectedID = null)
    {
        ViewData["GenreID"] = new SelectList(
            _context.Genres, "ID", "Name", selectedID);
    }

    private bool ValidateImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return true;
        }

        string extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension))
        {
            ModelState.AddModelError(
                "PictureUpload",
                "Chỉ chọn ảnh JPG, JPEG, PNG hoặc WEBP.");
            return false;
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            ModelState.AddModelError(
                "PictureUpload",
                "Ảnh phải có dung lượng tối đa 5 MB.");
            return false;
        }

        return true;
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        string folder = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(folder);

        string extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();
        string fileName = $"{Guid.NewGuid():N}{extension}";
        string fullPath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(
            fullPath, FileMode.CreateNew);

        await file.CopyToAsync(stream);

        return "/images/" + fileName;
    }

    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(m => m.GenreObj)
            .ToListAsync();

        return View(movies);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(m => m.GenreObj)
            .FirstOrDefaultAsync(m => m.ID == id);

        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    public IActionResult Create()
    {
        LoadGenres();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PictureUpload")]
        Movie movie)
    {
        ValidateImage(movie.PictureUpload);

        if (ModelState.IsValid)
        {
            movie.PicturePath =
                movie.PictureUpload != null &&
                movie.PictureUpload.Length > 0
                    ? await SaveImageAsync(movie.PictureUpload)
                    : "/images/no-image.jpg";

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        LoadGenres(movie.GenreID);
        return View(movie);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        LoadGenres(movie.GenreID);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("ID,Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PictureUpload")]
        Movie movie)
    {
        if (id != movie.ID)
        {
            return NotFound();
        }

        var existingMovie = await _context.Movies.FindAsync(id);

        if (existingMovie == null)
        {
            return NotFound();
        }

        ValidateImage(movie.PictureUpload);

        if (!ModelState.IsValid)
        {
            movie.PicturePath = existingMovie.PicturePath;
            LoadGenres(movie.GenreID);
            return View(movie);
        }

        existingMovie.Title = movie.Title;
        existingMovie.Summary = movie.Summary;
        existingMovie.ReleaseDate = movie.ReleaseDate;
        existingMovie.Genre = movie.Genre;
        existingMovie.GenreID = movie.GenreID;
        existingMovie.Price = movie.Price;
        existingMovie.Rated = movie.Rated;

        if (movie.PictureUpload != null &&
            movie.PictureUpload.Length > 0)
        {
            existingMovie.PicturePath =
                await SaveImageAsync(movie.PictureUpload);
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Movies.AnyAsync(m => m.ID == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .Include(m => m.GenreObj)
            .FirstOrDefaultAsync(m => m.ID == id);

        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
    private HoaDon ReadCart()
    {
        return HttpContext.Session.Get<HoaDon>("HoaDon")
            ?? new HoaDon();
    }

    private void SaveCart(HoaDon cart)
    {
        cart.TongTien = cart.ChiTietHoaDons.Sum(
            item => item.SoLuong * item.MovieObj.Price);

        HttpContext.Session.Set("HoaDon", cart);
    }

    public IActionResult Cart()
    {
        return View("AddToCart", ReadCart());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int id)
    {
        var movie = await _context.Movies
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ID == id);

        if (movie == null)
        {
            return NotFound();
        }

        var cart = ReadCart();
        var item = cart.ChiTietHoaDons
            .FirstOrDefault(x => x.MaMovie == id);

        if (item == null)
        {
            cart.ChiTietHoaDons.Add(new ChiTietHoaDon
            {
                MaMovie = movie.ID,
                MovieObj = movie,
                SoLuong = 1
            });
        }
        else
        {
            if (item.SoLuong >= 999)
            {
                TempData["CartError"] = "Số lượng tối đa là 999.";
                return RedirectToAction(nameof(Cart));
            }

            item.SoLuong++;
            item.MovieObj = movie;
        }

        SaveCart(cart);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateCart(int maMovies, int soLuong)
    {
        var cart = ReadCart();
        var item = cart.ChiTietHoaDons
            .FirstOrDefault(x => x.MaMovie == maMovies);

        if (soLuong < 1 || soLuong > 999)
        {
            TempData["CartError"] = "Số lượng phải từ 1 đến 999.";
            return RedirectToAction(nameof(Cart));
        }

        if (item != null)
        {
            item.SoLuong = soLuong;
            SaveCart(cart);
        }

        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int maMovies)
    {
        var cart = ReadCart();
        var item = cart.ChiTietHoaDons
            .FirstOrDefault(x => x.MaMovie == maMovies);

        if (item != null)
        {
            cart.ChiTietHoaDons.Remove(item);
            SaveCart(cart);
        }

        return RedirectToAction(nameof(Cart));
    }
    [HttpGet]
    public IActionResult Checkout()
    {
        if (!ReadCart().ChiTietHoaDons.Any())
        {
            TempData["CartError"] = "Vui lòng thêm phim vào giỏ hàng.";
            return RedirectToAction(nameof(Cart));
        }

        return View(new ShippingDetail());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(
        ShippingDetail detail,
        [FromServices] EmailService emailService)
    {
        var cart = ReadCart();

        if (!cart.ChiTietHoaDons.Any())
        {
            ModelState.AddModelError("", "Giỏ hàng đang trống.");
        }

        if (!ModelState.IsValid)
        {
            return View(detail);
        }

        var order = new HoaDon
        {
            ShippingName = detail.Name,
            ShippingAddress = detail.Address,
            ShippingPhone = detail.Mobile,
            ShippingEmail = detail.Email
        };
        var body = new StringBuilder();

        body.AppendLine($"Khách hàng: {detail.Name}");
        body.AppendLine($"Địa chỉ: {detail.Address}");
        body.AppendLine($"Điện thoại: {detail.Mobile}");
        body.AppendLine($"Email: {detail.Email}");
        body.AppendLine();
        body.AppendLine("Các phim đã đặt:");

        foreach (var item in cart.ChiTietHoaDons)
        {
            var movie = await _context.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == item.MaMovie);

            if (movie == null ||
                item.SoLuong < 1 ||
                item.SoLuong > 999)
            {
                ModelState.AddModelError(
                    "", "Giỏ hàng có sản phẩm hoặc số lượng không hợp lệ.");
                return View(detail);
            }

            decimal subtotal = movie.Price * item.SoLuong;

            order.ChiTietHoaDons.Add(new ChiTietHoaDon
            {
                MaMovie = movie.ID,
                SoLuong = item.SoLuong
            });

            order.TongTien += subtotal;

            body.AppendLine(
                $"{movie.Title} - SL: {item.SoLuong}" +
                $" - Đơn giá: {movie.Price:N0} đ" +
                $" - Thành tiền: {subtotal:N0} đ");
        }

        _context.HoaDons.Add(order);
        await _context.SaveChangesAsync();

        HttpContext.Session.Remove("HoaDon");
        TempData["OrderId"] = order.MaHoaDon;

        body.AppendLine();
        body.AppendLine($"Mã đơn hàng: {order.MaHoaDon}");
        body.AppendLine($"Tổng tiền: {order.TongTien:N0} đ");

        try
        {
            await emailService.SendAsync(
                detail.Email,
                $"Xác nhận đơn hàng #{order.MaHoaDon} - Nam Movie Store",
                body.ToString());
        }
        catch (Exception exception)
        {
            var logger = HttpContext.RequestServices
                .GetRequiredService<ILogger<MoviesController>>();

            logger.LogError(
                exception,
                "Không gửi được email cho đơn hàng {OrderId}.",
                order.MaHoaDon);

            TempData["EmailWarning"] =
                "Đơn hàng đã được lưu, nhưng chưa gửi được email xác nhận.";
        }

        return RedirectToAction(nameof(CheckoutCompleted));
    }

    [HttpGet]
    public IActionResult CheckoutCompleted()
    {
        if (TempData.Peek("OrderId") == null)
        {
            return RedirectToAction(nameof(Index));
        }

        return View();
    }
}