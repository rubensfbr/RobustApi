using FluentMigrator;

namespace RobustApi.Infrastructure.Migrations.Versions
{
    [Migration(1, "")]
    public class Version001 : ForwardOnlyMigration
    {
        public override void Up()
        {
            Create.Table("User")
                 .WithColumn("Id").AsGuid().PrimaryKey()
                 .WithColumn("CreatedOn").AsDateTime().NotNullable()
                 .WithColumn("Active").AsBoolean().NotNullable()
                 .WithColumn("Name").AsString(255).NotNullable()
                 .WithColumn("Email").AsString(255).NotNullable().Unique()
                 .WithColumn("Password").AsString(2000).NotNullable();
        }
    }
}