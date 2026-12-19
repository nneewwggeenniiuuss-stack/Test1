using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Template.Server.ViewComponents
{
    [ViewComponent(Name = "HeaderView")]
    public class HeaderViewComponent : ViewComponent
    {

        public HeaderViewComponent()
        {
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}


