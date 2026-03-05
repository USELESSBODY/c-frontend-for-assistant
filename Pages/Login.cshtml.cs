using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyWebApp.Pages
{
    public class LoginModel : PageModel
    {
        // در این مثال فقط نمایش UI داریم؛ منطق ورود واقعی در سمت سرور را خودت اضافه کن
        public void OnGet() { }
        public void OnPost()
        {
            // پردازش ورود (اختیاری)
        }
    }
}
