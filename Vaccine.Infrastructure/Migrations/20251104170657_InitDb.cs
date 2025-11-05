using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vaccine.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    IdRole = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.IdRole);
                });

            migrationBuilder.CreateTable(
                name: "Vaccine",
                columns: table => new
                {
                    IdVaccine = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetDisease = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Precautions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vaccine", x => x.IdVaccine);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdRole = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.IdUser);
                    table.ForeignKey(
                        name: "FK_User_Role_IdRole",
                        column: x => x.IdRole,
                        principalTable: "Role",
                        principalColumn: "IdRole");
                });

            migrationBuilder.CreateTable(
                name: "Appointment",
                columns: table => new
                {
                    IdAppointment = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdPatient = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdDoctor = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdVaccine = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointment", x => x.IdAppointment);
                    table.ForeignKey(
                        name: "FK_Appointment_User_IdDoctor",
                        column: x => x.IdDoctor,
                        principalTable: "User",
                        principalColumn: "IdUser");
                    table.ForeignKey(
                        name: "FK_Appointment_User_IdPatient",
                        column: x => x.IdPatient,
                        principalTable: "User",
                        principalColumn: "IdUser");
                    table.ForeignKey(
                        name: "FK_Appointment_Vaccine_IdVaccine",
                        column: x => x.IdVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "IdVaccine");
                });

            migrationBuilder.CreateTable(
                name: "ChatSession",
                columns: table => new
                {
                    IdChatSession = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Tittle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatSession", x => x.IdChatSession);
                    table.ForeignKey(
                        name: "FK_ChatSession_User_IdUser",
                        column: x => x.IdUser,
                        principalTable: "User",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecord",
                columns: table => new
                {
                    IdMedicalRecord = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Blood = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DOB = table.Column<DateTime>(type: "datetime", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    PrenancyStatus = table.Column<int>(type: "int", nullable: true),
                    Allergy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comorbidity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecord", x => x.IdMedicalRecord);
                    table.ForeignKey(
                        name: "FK_MedicalRecord_User_IdUser",
                        column: x => x.IdUser,
                        principalTable: "User",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "OffShift",
                columns: table => new
                {
                    IdOffShift = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdUser = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OffDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    StartShift = table.Column<int>(type: "int", nullable: true),
                    EndShift = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OffShift", x => x.IdOffShift);
                    table.ForeignKey(
                        name: "FK_OffShift_User_IdUser",
                        column: x => x.IdUser,
                        principalTable: "User",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "ChatMessage",
                columns: table => new
                {
                    IdChatMessage = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdChatSession = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MsgContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFromUser = table.Column<bool>(type: "bit", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessage", x => x.IdChatMessage);
                    table.ForeignKey(
                        name: "FK_ChatMessage_ChatSession_IdChatSession",
                        column: x => x.IdChatSession,
                        principalTable: "ChatSession",
                        principalColumn: "IdChatSession");
                });

            migrationBuilder.CreateTable(
                name: "VaccineHistory",
                columns: table => new
                {
                    IdVaccineHistory = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IdMedicalRecord = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IdVaccine = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VaccinationDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PreVaccinationCheck = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostVaccinationCheck = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdatedBy = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaccineHistory", x => x.IdVaccineHistory);
                    table.ForeignKey(
                        name: "FK_VaccineHistory_MedicalRecord_IdMedicalRecord",
                        column: x => x.IdMedicalRecord,
                        principalTable: "MedicalRecord",
                        principalColumn: "IdMedicalRecord");
                    table.ForeignKey(
                        name: "FK_VaccineHistory_Vaccine_IdVaccine",
                        column: x => x.IdVaccine,
                        principalTable: "Vaccine",
                        principalColumn: "IdVaccine");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_IdDoctor",
                table: "Appointment",
                column: "IdDoctor");

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_IdPatient",
                table: "Appointment",
                column: "IdPatient");

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_IdVaccine",
                table: "Appointment",
                column: "IdVaccine");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessage_IdChatSession",
                table: "ChatMessage",
                column: "IdChatSession");

            migrationBuilder.CreateIndex(
                name: "IX_ChatSession_IdUser",
                table: "ChatSession",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecord_IdUser",
                table: "MedicalRecord",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_OffShift_IdUser",
                table: "OffShift",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_User_IdRole",
                table: "User",
                column: "IdRole");

            migrationBuilder.CreateIndex(
                name: "IX_VaccineHistory_IdMedicalRecord",
                table: "VaccineHistory",
                column: "IdMedicalRecord");

            migrationBuilder.CreateIndex(
                name: "IX_VaccineHistory_IdVaccine",
                table: "VaccineHistory",
                column: "IdVaccine");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointment");

            migrationBuilder.DropTable(
                name: "ChatMessage");

            migrationBuilder.DropTable(
                name: "OffShift");

            migrationBuilder.DropTable(
                name: "VaccineHistory");

            migrationBuilder.DropTable(
                name: "ChatSession");

            migrationBuilder.DropTable(
                name: "MedicalRecord");

            migrationBuilder.DropTable(
                name: "Vaccine");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Role");
        }
    }
}
