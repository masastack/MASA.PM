// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace MASA.PM.Infrastructure.EFCore.PostgreSql.EntityConfigurations;

internal class AppConfigEntityTypeConfiguration : AppEntityTypeConfigurationBase
{
    protected override string Varchar(int maxLength) => $"varchar({maxLength})";
    protected override string SmallIntType => "smallint";
    protected override string TimestampDefaultSql => "now()";
}
