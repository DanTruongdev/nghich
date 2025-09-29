using Microsoft.Playwright;

class Program
{
    public static async Task Main()
    {
        // using var playwright = await Playwright.CreateAsync();
        // var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        // {
        //     Headless = false // Đặt false để trình duyệt mở giao diện
        // });
        // var page = await browser.NewPageAsync();
        // await page.GotoAsync("https://nhansu.mst.gov.vn/");
        // await page.FillAsync("input[id='UserName']", "canbodaumoiVuTCCB");
        // await page.FillAsync("input[id='Password']", "102030jqk");
        // // Nhấn bào button đăng nhập
        // await page.PressAsync("input[id='submitBtn']", "Enter");
        // // Chờ trang tải xong
        // await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        // await page.GotoAsync("https://nhansu.mst.gov.vn/LyLich2CArea/LyLich2C");
        // // để im không đóng trình duyệt
        // Console.ReadLine();
        await CallMillionApisAsync();
    }
    async static Task CallMillionApisAsync()
    {
        var client = new HttpClient();
        int total = 1000000;
        var tasks = new List<Task<string>>();
        for (int i = 0; i < total; i++)
        {
            string url = $"http://113.20.123.20:8704/";
            tasks.Add(client.GetStringAsync(url));
        }
        Console.WriteLine("Start calling million APIs...");
        var results = await Task.WhenAll(tasks);
    }
}