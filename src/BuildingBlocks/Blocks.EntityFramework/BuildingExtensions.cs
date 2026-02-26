using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Blocks.EntityFramework;

public static class BuildingExtensions
{
    public static PropertyBuilder<TEnum> HasEnumConversion<TEnum>(this PropertyBuilder<TEnum> builder) where TEnum : Enum
    {
        return builder.HasConversion(
            v => v.ToString(),
            v => (TEnum)Enum.Parse(typeof(TEnum), v)
        );
    }
}
