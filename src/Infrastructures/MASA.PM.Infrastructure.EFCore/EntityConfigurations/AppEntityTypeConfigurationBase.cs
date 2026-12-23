// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace MASA.PM.Infrastructure.EFCore.EntityConfigurations;

/// <summary>
/// App 实体类型配置基类，包含所有共同逻辑；各数据库提供方只需实现类型字符串的差异部分。
/// </summary>
public abstract class AppEntityTypeConfigurationBase : IEntityTypeConfiguration<App>
{
    /// <summary>返回适合当前数据库的可变长字符串列类型，如 varchar(100) / nvarchar(100)。</summary>
    protected abstract string Varchar(int maxLength);

    /// <summary>返回适合当前数据库的小整数列类型，如 smallint / tinyint。</summary>
    protected abstract string SmallIntType { get; }

    /// <summary>返回 ModificationTime 列的默认值 SQL 表达式，如 now() / SYSDATETIME()。</summary>
    protected abstract string TimestampDefaultSql { get; }

    public void Configure(EntityTypeBuilder<App> builder)
    {
        builder.Property(m => m.Name).HasColumnType(Varchar(100));
        // Identity 始终使用 varchar（不受数据库方言影响）
        builder.Property(m => m.Identity).HasColumnType("varchar(100)");
        builder.Property(m => m.Type).HasColumnType(SmallIntType);
        builder.Property(m => m.ServiceType).HasColumnType(SmallIntType);
        builder.Property(m => m.Description).HasColumnType(Varchar(255));
        builder.Property(m => m.RepositoryUrl).HasColumnType(Varchar(500));
        builder.Property(m => m.Branch).HasColumnType(Varchar(100));
        builder.Property(m => m.SourceProjectName).HasColumnType(Varchar(200));
        builder.Property(m => m.SourceEnvironment).HasColumnType(Varchar(100));
        builder.Property(m => m.ModificationTime).HasDefaultValueSql(TimestampDefaultSql);
    }
}
