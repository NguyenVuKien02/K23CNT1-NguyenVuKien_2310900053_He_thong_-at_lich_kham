using Microsoft.AspNetCore.Razor.TagHelpers;
using PhongKham.Common.Enums;
using PhongKham.Common.Helpers;

namespace PhongKham.Web.TagHelpers;

[HtmlTargetElement("trang-thai-hoa-don")]
public class TrangThaiHoaDonBadgeTagHelper : TagHelper
{
    [HtmlAttributeName("trang-thai")]
    public TrangThaiHoaDon TrangThai { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var cssClass = TrangThai switch
        {
            TrangThaiHoaDon.ChuaThanhToan => "pk-status-cho-xac-nhan",
            TrangThaiHoaDon.DaThanhToan => "pk-status-hoan-thanh",
            TrangThaiHoaDon.DaHuy => "pk-status-da-huy",
            _ => "pk-status-vang-mat"
        };

        var label = EnumDisplayHelper.TenTrangThaiHoaDon(TrangThai);

        output.TagName = "span";
        output.TagMode = TagMode.StartTagAndEndTag;

        var existingClass = output.Attributes["class"]?.Value?.ToString();
        var mergedClass = string.IsNullOrWhiteSpace(existingClass)
            ? $"badge rounded-pill pk-status-badge {cssClass}"
            : $"badge rounded-pill pk-status-badge {cssClass} {existingClass}";

        output.Attributes.SetAttribute("class", mergedClass);
        output.Content.SetContent(label);
    }
}
