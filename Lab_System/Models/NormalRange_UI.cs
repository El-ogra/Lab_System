using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab_System.Models;

public partial class NormalRange
{
    [NotMapped]
    public int AgeFromValue { get; set; } = 0;

    [NotMapped]
    public string AgeFromUnit { get; set; } = "سنة"; // الافتراضي سنوات

    [NotMapped]
    public int AgeToValue { get; set; } = 100;

    [NotMapped]
    public string AgeToUnit { get; set; } = "سنة";

    /// <summary>
    /// تحويل قيم الواجهة (يوم/شهر/سنة) إلى أيام خام لقاعدة البيانات
    /// </summary>
    public void UpdateDaysFromUI()
    {
        AgeFromDays = ConvertToDays(AgeFromValue, AgeFromUnit);
        AgeToDays = ConvertToDays(AgeToValue, AgeToUnit);
    }

    /// <summary>
    /// تحويل الأيام المخزنة إلى قيم مفهومة للواجهة عند التحميل لمعدل موجود
    /// </summary>
    public void UpdateUIFromDays()
    {
        (AgeFromValue, AgeFromUnit) = ConvertFromDays(AgeFromDays);
        (AgeToValue, AgeToUnit) = ConvertFromDays(AgeToDays);
    }

    private int ConvertToDays(int value, string unit)
    {
        return unit switch
        {
            "يوم" => value,
            "شهر" => value * 30,
            "سنة" => value * 365,
            _ => value
        };
    }

    private (int value, string unit) ConvertFromDays(int days)
    {
        // إذا كان يقبل القسمة على 365 فهو سنة
        if (days > 0 && days % 365 == 0) return (days / 365, "سنة");
        // إذا كان يقبل القسمة على 30 فهو شهر
        if (days > 0 && days % 30 == 0) return (days / 30, "شهر");
        // غير ذلك فهو يوم
        return (days, "يوم");
    }
}
