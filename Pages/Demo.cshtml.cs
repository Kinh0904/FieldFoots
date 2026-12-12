using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FieldFoots.Pages
{
    public class DemoModel : PageModel
    {
        [BindProperty]
        public string? UserName { get; set; }

        public string Message { get; set; } = "Chưa có dữ liệu nhập vào";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (!string.IsNullOrWhiteSpace(UserName))
            {
                Message = $"Chào {UserName}, dữ liệu của bạn đã được xử lý trực tiếp bằng C#";
            }
        }
    }
}
