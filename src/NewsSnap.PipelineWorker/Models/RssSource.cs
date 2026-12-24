using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewsSnap.PipelineWorker.Models;

public class RssSource
{
    public string Name { get; set; } = "";

    public string Url { get; set; } = "";

    public string Language { get; set; } = "";

    public string Category { get; set; } = "";
}