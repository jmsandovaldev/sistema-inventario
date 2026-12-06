using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VentasSiul.API.Migrations
{
    /// <inheritdoc />
    public partial class Fase6_MigracionCompleta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Iva",
                table: "Compras");

            migrationBuilder.RenameColumn(
                name: "Iva",
                table: "Ventas",
                newName: "DescuentoTotal");

            migrationBuilder.RenameColumn(
                name: "FormaPago",
                table: "Ventas",
                newName: "FormaPagoVenta");

            migrationBuilder.RenameColumn(
                name: "UnidadMedida",
                table: "Productos",
                newName: "UnidadVenta");

            migrationBuilder.RenameColumn(
                name: "Ubicacion",
                table: "Productos",
                newName: "Pasillo");

            migrationBuilder.RenameColumn(
                name: "ImagenUrl",
                table: "Productos",
                newName: "Nivel");

            migrationBuilder.RenameColumn(
                name: "Factura",
                table: "Compras",
                newName: "NumeroDocumento");

            migrationBuilder.RenameColumn(
                name: "EstaActivo",
                table: "Clientes",
                newName: "Activo");

            migrationBuilder.RenameColumn(
                name: "Activa",
                table: "Categorias",
                newName: "Activo");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Ventas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EstaFacturada",
                table: "Ventas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Ventas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Folio",
                table: "Ventas",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "Ventas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "Ventas",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "Usuarios",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Rol",
                table: "Usuarios",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Usuarios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "Usuarios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Proveedores",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "Proveedores",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "Proveedores",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CodigoBarras",
                table: "Productos",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Productos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "CantidadMinMayoreo",
                table: "Productos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Estante",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FactorConversion",
                table: "Productos",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Productos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioMayoreo",
                table: "Productos",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Tipo",
                table: "Productos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UnidadBase",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "Productos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "PagosVenta",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "PagosVenta",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "PagosVenta",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "PagosVenta",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Cantidad",
                table: "DetallesVenta",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "DetallesVenta",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AplicoMayoreo",
                table: "DetallesVenta",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Descuento",
                table: "DetallesVenta",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "DetallesVenta",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "DetallesVenta",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrecioOriginal",
                table: "DetallesVenta",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TipoDescuento",
                table: "DetallesVenta",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "DetallesVenta",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Cantidad",
                table: "DetallesCompra",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "DetallesCompra",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "DetallesCompra",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "DetallesCompra",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "DetallesCompra",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Compras",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaActualizacion",
                table: "Compras",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Compras",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Folio",
                table: "Compras",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "Compras",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoDocumento",
                table: "Compras",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "Compras",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Clientes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "Clientes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaActualizacion",
                table: "Categorias",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaBaja",
                table: "Categorias",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoBaja",
                table: "Categorias",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioBajaId",
                table: "Categorias",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RolUsuario",
                table: "AuditLogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Configuraciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Clave = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaBaja = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioBajaId = table.Column<int>(type: "int", nullable: true),
                    MotivoBaja = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configuraciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Consecutivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoDocumento = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Año = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    UltimoConsecutivo = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaBaja = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioBajaId = table.Column<int>(type: "int", nullable: true),
                    MotivoBaja = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consecutivos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Facturas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VentaId = table.Column<int>(type: "int", nullable: false),
                    Folio = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Serie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaFacturacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RFC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RazonSocial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegimenFiscal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsoCFDI = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodigoPostalFiscal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetodoPago = table.Column<int>(type: "int", nullable: false),
                    FormaPagoSat = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseGravable = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Iva = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FolioFiscal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaTimbrado = table.Column<DateTime>(type: "datetime2", nullable: true),
                    XmlUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PdfUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstadoSAT = table.Column<int>(type: "int", nullable: true),
                    MotivoCancelacion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaCancelacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaBaja = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioBajaId = table.Column<int>(type: "int", nullable: true),
                    MotivoBaja = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facturas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Facturas_Ventas_VentaId",
                        column: x => x.VentaId,
                        principalTable: "Ventas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductosComponentes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoPadreId = table.Column<int>(type: "int", nullable: false),
                    ComponenteId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaBaja = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsuarioBajaId = table.Column<int>(type: "int", nullable: true),
                    MotivoBaja = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductosComponentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductosComponentes_Productos_ComponenteId",
                        column: x => x.ComponenteId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductosComponentes_Productos_ProductoPadreId",
                        column: x => x.ProductoPadreId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_Folio",
                table: "Ventas",
                column: "Folio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Username",
                table: "Usuarios",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_CodigoBarras",
                table: "Productos",
                column: "CodigoBarras",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Compras_Folio",
                table: "Compras",
                column: "Folio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Configuraciones_Clave",
                table: "Configuraciones",
                column: "Clave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Consecutivos_TipoDocumento_Año_Mes",
                table: "Consecutivos",
                columns: new[] { "TipoDocumento", "Año", "Mes" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_Folio",
                table: "Facturas",
                column: "Folio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_VentaId",
                table: "Facturas",
                column: "VentaId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductosComponentes_ComponenteId",
                table: "ProductosComponentes",
                column: "ComponenteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductosComponentes_ProductoPadreId",
                table: "ProductosComponentes",
                column: "ProductoPadreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Configuraciones");

            migrationBuilder.DropTable(
                name: "Consecutivos");

            migrationBuilder.DropTable(
                name: "Facturas");

            migrationBuilder.DropTable(
                name: "ProductosComponentes");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_Folio",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Username",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Productos_CodigoBarras",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Compras_Folio",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "EstaFacturada",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "Folio",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "CantidadMinMayoreo",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Estante",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "FactorConversion",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "PrecioMayoreo",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "UnidadBase",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "PagosVenta");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "PagosVenta");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "PagosVenta");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "PagosVenta");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "AplicoMayoreo",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "Descuento",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "PrecioOriginal",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "TipoDescuento",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "DetallesCompra");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "DetallesCompra");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "DetallesCompra");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "DetallesCompra");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "FechaActualizacion",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "Folio",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "TipoDocumento",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Compras");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "FechaActualizacion",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "FechaBaja",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "MotivoBaja",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "UsuarioBajaId",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "RolUsuario",
                table: "AuditLogs");

            migrationBuilder.RenameColumn(
                name: "FormaPagoVenta",
                table: "Ventas",
                newName: "FormaPago");

            migrationBuilder.RenameColumn(
                name: "DescuentoTotal",
                table: "Ventas",
                newName: "Iva");

            migrationBuilder.RenameColumn(
                name: "UnidadVenta",
                table: "Productos",
                newName: "UnidadMedida");

            migrationBuilder.RenameColumn(
                name: "Pasillo",
                table: "Productos",
                newName: "Ubicacion");

            migrationBuilder.RenameColumn(
                name: "Nivel",
                table: "Productos",
                newName: "ImagenUrl");

            migrationBuilder.RenameColumn(
                name: "NumeroDocumento",
                table: "Compras",
                newName: "Factura");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Clientes",
                newName: "EstaActivo");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Categorias",
                newName: "Activa");

            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Rol",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "CodigoBarras",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<int>(
                name: "Cantidad",
                table: "DetallesVenta",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AlterColumn<int>(
                name: "Cantidad",
                table: "DetallesCompra",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AddColumn<decimal>(
                name: "Iva",
                table: "Compras",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }
    }
}
