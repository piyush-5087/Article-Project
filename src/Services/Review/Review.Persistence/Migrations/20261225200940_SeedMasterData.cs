using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Review.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedMasterData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO [AssetTypeDefinition]
                (Id, Name, Description, MaxAssetCount, AllowedFileExtensions, DefaultFileExtension, MaxFileSizeInMB)
                VALUES
                (1, 'Manuscript', 'Manuscript', 1, '[""pdf""]', 'pdf', 50),
                (10, 'Supplementary', 'Supplementary File', 12, '[]', 'pdf', 10),
                (11, 'Figure', 'HTML Figure', 12, '[""jpg"",""png"",""tif"",""tiff"",""eps""]', 'tif', 10),
                (12, 'DataSheet', 'Data Sheet', 12, '[""csv"",""xls""]', 'csv', 1);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [AssetTypeDefinition] WHERE Id IN (1, 10, 11, 12);");
        }
    }
}
