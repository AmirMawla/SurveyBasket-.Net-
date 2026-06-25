using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyBasket.DAL.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserHashDynamicValue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6dc6528a-b280-4770-9eae-82671ee81ef7",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEO7b5eiILV8WwsxTKs0oqzLnJP2mJfOmhkZ4M0pXrn5LS0Q1MnyNKaGKVGwGJaGrCQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6dc6528a-b280-4770-9eae-82671ee81ef7",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPA/Hh1MxPxo4HYCF9zpAz44tz23Ah+++xEtyCscVneAZrwo+/HbTQAw+X3/wOBm2g==");
        }
    }
}
