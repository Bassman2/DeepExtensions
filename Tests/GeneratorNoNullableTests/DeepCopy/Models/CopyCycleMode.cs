using DeepExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace GeneratorNoNullableTests.DeepCopy.Models;

[DeepCopy]
public partial class CopyCycleMode
{
    public string Name { get; set; } = "";
    public CopyCycleMode Self { get; set; }
    public CopyCycleMode Partner { get; set; }
    public List<CopyCycleMode> Children { get; set; } = [];
}