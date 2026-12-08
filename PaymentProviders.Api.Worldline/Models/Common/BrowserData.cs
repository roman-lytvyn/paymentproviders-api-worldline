using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class BrowserData
{
    /// <summary>ColorDepth in bits. Value is returned from the screen.colorDepth property. If you use the latest version of our JavaScript Client SDK, we will collect this data and include it in the encryptedCustomerInput property. We will then automatically populate this data if available. Note: This data can only be collected if JavaScript is enabled in the browser. This means that 3-D Secure version 2.1 requires the use of JavaScript to enabled. In the upcoming version 2.2 of the specification this is no longer a requirement.</summary>
    [JsonProperty("colorDepth")]
    public long? ColorDepth { get; set; }

    /// <summary>true =Java is enabled in the browser false = Java is not enabled in the browser Value is returned from the navigator.javaEnabled property. If you use the latest version of our JavaScript Client SDK, we will collect this data and include it in the encryptedCustomerInput property. We will then automatically populate this data if available. Note: This data can only be collected if JavaScript is enabled in the browser. This means that 3-D Secure version 2.1 requires the use of JavaScript to enabled. In the upcoming version 2.2 of the specification this is no longer a requirement.</summary>
    [JsonProperty("javaEnabled")]
    public bool? JavaEnabled { get; set; }

    /// <summary>true = JavaScript is enabled in the browser. false = JavaScript is not enabled in the browser. In this case the following parameters are not mandatory anymore: colorDepth, javaEnabled, screenHeight, screenWidth, timezoneOffsetUtcMinutes.</summary>
    [JsonProperty("javaScriptEnabled")]
    public bool? JavaScriptEnabled { get; set; }

    /// <summary>Height of the screen in pixels. Value is returned from the screen.height property. If you use the latest version of our JavaScript Client SDK, we will collect this data and include it in the encryptedCustomerInput property. We will then automatically populate this data if available. Note: This data can only be collected if JavaScript is enabled in the browser. This means that 3-D Secure version 2.1 requires the use of JavaScript to enabled. In the upcoming version 2.2 of the specification this is no longer a requirement.</summary>
    [JsonProperty("screenHeight")]
    public string? ScreenHeight { get; set; }

    /// <summary>Width of the screen in pixels. Value is returned from the screen.width property. If you use the latest version of our JavaScript Client SDK, we will collect this data and include it in the encryptedCustomerInput property. We will then automatically populate this data if available. Note: This data can only be collected if JavaScript is enabled in the browser. This means that 3-D Secure version 2.1 requires the use of JavaScript to enabled. In the upcoming version 2.2 of the specification this is no longer a requirement.</summary>
    [JsonProperty("screenWidth")]
    public string? ScreenWidth { get; set; }
}
