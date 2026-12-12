using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FieldFoots.Pages
{
    public class IndexModel : PageModel
    {
        public List<PitchItem> FeaturedPitches { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Keyword { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? PitchType { get; set; }

        public void OnGet()
        {
            // Dữ liệu mẫu phục vụ hiển thị demo trang chủ
            var allPitches = new List<PitchItem>
            {
                new PitchItem { Id = 1, Name = "Sân Bóng Đá TW3 - Sân A1", Type = "Sân 5 người", Address = "Quận Thanh Khê, Đà Nẵng", PricePerHour = 250000, Rating = 4.9, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1529900748604-07564a03e7a6?auto=format&fit=crop&w=800&q=80" },
                new PitchItem { Id = 2, Name = "Sân Cỏ Nhân Tạo Hòa Khánh", Type = "Sân 7 người", Address = "Quận Liên Chiểu, Đà Nẵng", PricePerHour = 400000, Rating = 4.8, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1575361204480-aadea25e6e68?auto=format&fit=crop&w=800&q=80" },
                new PitchItem { Id = 3, Name = "Tuyên Sơn Sport Complex", Type = "Sân 11 người", Address = "Quận Hải Châu, Đà Nẵng", PricePerHour = 850000, Rating = 5.0, IsAvailable = false, ImageUrl = "https://images.unsplash.com/photo-1518605368461-1ee7e330d451?auto=format&fit=crop&w=800&q=80" },
                new PitchItem { Id = 4, Name = "Sân Bóng Đá Chuyên Việt", Type = "Sân 5 người", Address = "Quận Hải Châu, Đà Nẵng", PricePerHour = 280000, Rating = 4.7, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1459865264687-595d652de67e?auto=format&fit=crop&w=800&q=80" },
                new PitchItem { Id = 5, Name = "Sân Bóng Đá Duy Tân", Type = "Sân 7 người", Address = "Quận Cẩm Lệ, Đà Nẵng", PricePerHour = 380000, Rating = 4.6, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1551958219-acbc608c6377?auto=format&fit=crop&w=800&q=80" },
                new PitchItem { Id = 6, Name = "Sân Bóng Đá Sơn Trà Arena", Type = "Sân 5 người", Address = "Quận Sơn Trà, Đà Nẵng", PricePerHour = 260000, Rating = 4.8, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1574629810360-7efbbe195018?auto=format&fit=crop&w=800&q=80" }
            };

            // Lọc dữ liệu nếu người dùng bấm tìm kiếm trên trang chủ
            if (!string.IsNullOrWhiteSpace(Keyword))
            {
                allPitches = allPitches
                    .Where(p => p.Name.Contains(Keyword, StringComparison.OrdinalIgnoreCase)
                             || p.Address.Contains(Keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(PitchType) && PitchType != "Tất cả")
            {
                allPitches = allPitches.Where(p => p.Type == PitchType).ToList();
            }

            FeaturedPitches = allPitches;
        }
    }

    // Class tạm đại diện cho thông tin sân (sẽ chuyển sang thư mục Models ở bước sau)
    public class PitchItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal PricePerHour { get; set; }
        public double Rating { get; set; }
        public bool IsAvailable { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}