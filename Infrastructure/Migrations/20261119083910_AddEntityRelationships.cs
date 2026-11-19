using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEntityRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_studentgroups_groupid",
                table: "studentgroups",
                column: "groupid");

            migrationBuilder.CreateIndex(
                name: "IX_studentgroups_studentid",
                table: "studentgroups",
                column: "studentid");

            migrationBuilder.CreateIndex(
                name: "IX_groups_courseid",
                table: "groups",
                column: "courseid");

            migrationBuilder.CreateIndex(
                name: "IX_groups_mentorid",
                table: "groups",
                column: "mentorid");

            migrationBuilder.AddForeignKey(
                name: "FK_groups_courses_courseid",
                table: "groups",
                column: "courseid",
                principalTable: "courses",
                principalColumn: "courseid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_groups_mentors_mentorid",
                table: "groups",
                column: "mentorid",
                principalTable: "mentors",
                principalColumn: "mentorid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_studentgroups_groups_groupid",
                table: "studentgroups",
                column: "groupid",
                principalTable: "groups",
                principalColumn: "groupid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_studentgroups_students_studentid",
                table: "studentgroups",
                column: "studentid",
                principalTable: "students",
                principalColumn: "studentid",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_groups_courses_courseid",
                table: "groups");

            migrationBuilder.DropForeignKey(
                name: "FK_groups_mentors_mentorid",
                table: "groups");

            migrationBuilder.DropForeignKey(
                name: "FK_studentgroups_groups_groupid",
                table: "studentgroups");

            migrationBuilder.DropForeignKey(
                name: "FK_studentgroups_students_studentid",
                table: "studentgroups");

            migrationBuilder.DropIndex(
                name: "IX_studentgroups_groupid",
                table: "studentgroups");

            migrationBuilder.DropIndex(
                name: "IX_studentgroups_studentid",
                table: "studentgroups");

            migrationBuilder.DropIndex(
                name: "IX_groups_courseid",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "IX_groups_mentorid",
                table: "groups");
        }
    }
}
