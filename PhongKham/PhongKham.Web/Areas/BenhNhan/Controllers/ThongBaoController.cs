using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhongKham.Business.Services;
using PhongKham.Common.Constants;
using PhongKham.Web.Controllers;

namespace PhongKham.Web.Areas.BenhNhan.Controllers;

[Area("BenhNhan")]
[Authorize(Roles = RoleNames.Patient)]
public class ThongBaoController : ThongBaoAreaControllerBase
{
    public ThongBaoController(IThongBaoService thongBaoService) : base(thongBaoService)
    {
    }

    protected override string AreaName => "BenhNhan";
}
