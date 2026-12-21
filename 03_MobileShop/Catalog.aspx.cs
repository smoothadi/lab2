using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MobileShop
{
    public partial class Catalog : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var phones = new[]
            {
                new { Name = "iPhone 14",  Brand = "Apple",   Price = 60000 },
                new { Name = "Galaxy S23", Brand = "Samsung", Price = 50000 },
                new { Name = "Pixel 7",    Brand = "Google",  Price = 40000 }
            };
            rptPhones.DataSource = phones;
            rptPhones.DataBind();
        }
    }
}
