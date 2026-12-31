using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auth.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        SET IDENTITY_INSERT [AspNetRoles] ON;
        INSERT INTO [AspNetRoles] (Id, Type, Description, Name, NormalizedName, ConcurrencyStamp)
        VALUES
        (1,  'EOF',       'Editorial Office',     'EOF',       'EOF',       NEWID()),
        (4,  'USERADMIN', 'User admin',           'USERADMIN', 'USERADMIN', NEWID()),
        (11, 'AUT',       'Author',               'AUT',       'AUT',       NEWID()),
        (12, 'CORAUT',    'Corresponding Author', 'CORAUT',    'CORAUT',    NEWID()),
        (21, 'REVED',     'Review Editor',        'REVED',     'REVED',     NEWID()),
        (22, 'REV',       'Reviewer',             'REV',       'REV',       NEWID());
        SET IDENTITY_INSERT [AspNetRoles] OFF;
    ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [AspNetRoles] WHERE Id IN (1, 4, 11, 12, 21, 22);");
        }
    }
}
