using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Worldline.Models;

public class ProductDirectory
{
    /// <summary>List of entries in the directory</summary>
    [JsonProperty("entries")]
    public List<DirectoryEntry>? Entries { get; set; }
}
