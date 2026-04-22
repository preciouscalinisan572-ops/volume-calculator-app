using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty] public double BottomLength { get; set; }
    [BindProperty] public double BottomWidth { get; set; }

    [BindProperty] public double TopLength { get; set; }
    [BindProperty] public double TopWidth { get; set; }

    [BindProperty] public double Height { get; set; }
    [BindProperty] public double TwistFactor { get; set; }

    public double Result { get; set; }
    public bool HasResult { get; set; }

    public void OnPost()
    {
        double A1 = BottomLength * BottomWidth;
        double A2 = TopLength * TopWidth;

        double frustumVolume = (Height / 3.0) * (A1 + A2 + Math.Sqrt(A1 * A2));

        Result = frustumVolume * TwistFactor;

        HasResult = true;
    }
}