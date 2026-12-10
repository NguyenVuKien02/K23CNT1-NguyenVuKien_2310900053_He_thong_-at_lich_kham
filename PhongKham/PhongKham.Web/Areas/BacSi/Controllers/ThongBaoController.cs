using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Web.Controllers;

namespace PhongKham.Web.Areas.BacSi.Controllers;

[Area("BacSi")]
[Authorize(Roles = RoleNames.Doctor)]
public class ThongBaoController : ThongBaoAreaControllerBase
{
    public ThongBaoController(IThongBaoService thongBaoService) : base(thongBaoService)
    {
    }

    protected override string AreaName => "BacSi";
}
