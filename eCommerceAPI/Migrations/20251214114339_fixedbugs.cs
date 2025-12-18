using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eCommerceAPI.Migrations
{
    /// <inheritdoc />
    public partial class fixedbugs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subject",
                table: "Contacts");

            migrationBuilder.AddColumn<Guid>(
                name: "SubjectId",
                table: "Contacts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_SubjectId",
                table: "Contacts",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Subjects_SubjectId",
                table: "Contacts",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Subjects_SubjectId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_SubjectId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "Contacts");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "Contacts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
