using FluentMigrator;

namespace RobustApi.Infrastructure.Migrations.Versions
{
    [Migration(2, "create table product")]

    public class Version002 : ForwardOnlyMigration
    {
        public override void Up()
        {
            Create.Table("Products")
                  .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                  .WithColumn("Name").AsString(255).NotNullable()
                  .WithColumn("Price").AsDouble().NotNullable()
                  .WithColumn("Quantity").AsInt32().NotNullable();
        }
    }

}
