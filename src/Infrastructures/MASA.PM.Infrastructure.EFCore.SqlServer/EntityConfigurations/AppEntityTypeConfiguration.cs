// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace MASA.PM.Infrastructure.EFCore.SqlServer.EntityConfigurations;

internal class AppConfigEntityTypeConfiguration : AppEntityTypeConfigurationBase
{
    protected override string Varchar(int maxLength) => $"nvarchar({maxLength})";
    protected override string SmallIntType => "tinyint";
    protected override string TimestampDefaultSql => "SYSDATETIME()";
}
