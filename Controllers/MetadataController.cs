using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using TestOData.Models;
using System.Text;

namespace TestOData.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Tags("Metadata")]
    public class MetadataController : ControllerBase
    {
        /// <summary>
        /// Get the CSDL metadata for the OData service
        /// </summary>
        [HttpGet("csdl")]
        public IActionResult GetCsdl()
        {
            var edmModel = GetEdmModel();
            var csdl = GenerateCsdl(edmModel);
            
            return Content(csdl, "application/xml");
        }

        private static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();
            
            builder.EntitySet<Student>("Students");
            builder.EntitySet<Course>("Courses");
            builder.EntitySet<Grade>("Grades");
            
            return builder.GetEdmModel();
        }

        private static string GenerateCsdl(IEdmModel model)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<edmx:Edmx Version=\"4.0\" xmlns:edmx=\"http://docs.oasis-open.org/odata/ns/edmx\">");
            sb.AppendLine("  <edmx:DataServices>");
            sb.AppendLine("    <Schema Namespace=\"TestOData.Models\" xmlns=\"http://docs.oasis-open.org/odata/ns/edm\">");
            
            // Student Entity Type
            sb.AppendLine("      <EntityType Name=\"Student\">");
            sb.AppendLine("        <Key>");
            sb.AppendLine("          <PropertyRef Name=\"Id\" />");
            sb.AppendLine("        </Key>");
            sb.AppendLine("        <Property Name=\"Id\" Type=\"Edm.Int32\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"FirstName\" Type=\"Edm.String\" MaxLength=\"100\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"LastName\" Type=\"Edm.String\" MaxLength=\"100\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"Email\" Type=\"Edm.String\" MaxLength=\"100\" />");
            sb.AppendLine("        <Property Name=\"EnrollmentDate\" Type=\"Edm.DateTimeOffset\" Nullable=\"false\" />");
            sb.AppendLine("        <NavigationProperty Name=\"Grades\" Type=\"Collection(TestOData.Models.Grade)\" />");
            sb.AppendLine("      </EntityType>");
            
            // Course Entity Type
            sb.AppendLine("      <EntityType Name=\"Course\">");
            sb.AppendLine("        <Key>");
            sb.AppendLine("          <PropertyRef Name=\"Id\" />");
            sb.AppendLine("        </Key>");
            sb.AppendLine("        <Property Name=\"Id\" Type=\"Edm.Int32\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"Title\" Type=\"Edm.String\" MaxLength=\"100\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"Description\" Type=\"Edm.String\" MaxLength=\"500\" />");
            sb.AppendLine("        <Property Name=\"Credits\" Type=\"Edm.Int32\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"CourseCode\" Type=\"Edm.String\" MaxLength=\"20\" />");
            sb.AppendLine("        <NavigationProperty Name=\"Grades\" Type=\"Collection(TestOData.Models.Grade)\" />");
            sb.AppendLine("      </EntityType>");
            
            // Grade Entity Type
            sb.AppendLine("      <EntityType Name=\"Grade\">");
            sb.AppendLine("        <Key>");
            sb.AppendLine("          <PropertyRef Name=\"Id\" />");
            sb.AppendLine("        </Key>");
            sb.AppendLine("        <Property Name=\"Id\" Type=\"Edm.Int32\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"StudentId\" Type=\"Edm.Int32\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"CourseId\" Type=\"Edm.Int32\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"GradeValue\" Type=\"Edm.Decimal\" Nullable=\"false\" />");
            sb.AppendLine("        <Property Name=\"LetterGrade\" Type=\"Edm.String\" MaxLength=\"2\" />");
            sb.AppendLine("        <Property Name=\"DateAssigned\" Type=\"Edm.DateTimeOffset\" Nullable=\"false\" />");
            sb.AppendLine("        <NavigationProperty Name=\"Student\" Type=\"TestOData.Models.Student\" Nullable=\"false\" />");
            sb.AppendLine("        <NavigationProperty Name=\"Course\" Type=\"TestOData.Models.Course\" Nullable=\"false\" />");
            sb.AppendLine("      </EntityType>");
            
            // Entity Container
            sb.AppendLine("      <EntityContainer Name=\"Container\">");
            sb.AppendLine("        <EntitySet Name=\"Students\" EntityType=\"TestOData.Models.Student\">");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Grades\" Target=\"Grades\" />");
            sb.AppendLine("        </EntitySet>");
            sb.AppendLine("        <EntitySet Name=\"Courses\" EntityType=\"TestOData.Models.Course\">");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Grades\" Target=\"Grades\" />");
            sb.AppendLine("        </EntitySet>");
            sb.AppendLine("        <EntitySet Name=\"Grades\" EntityType=\"TestOData.Models.Grade\">");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Student\" Target=\"Students\" />");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Course\" Target=\"Courses\" />");
            sb.AppendLine("        </EntitySet>");
            sb.AppendLine("      </EntityContainer>");
            
            // Entity Container
            sb.AppendLine("      <EntityContainer Name=\"Container\">");
            sb.AppendLine("        <EntitySet Name=\"Students\" EntityType=\"TestOData.Models.Student\">");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Grades\" Target=\"Grades\" />");
            sb.AppendLine("        </EntitySet>");
            sb.AppendLine("        <EntitySet Name=\"Courses\" EntityType=\"TestOData.Models.Course\">");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Grades\" Target=\"Grades\" />");
            sb.AppendLine("        </EntitySet>");
            sb.AppendLine("        <EntitySet Name=\"Grades\" EntityType=\"TestOData.Models.Grade\">");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Student\" Target=\"Students\" />");
            sb.AppendLine("          <NavigationPropertyBinding Path=\"Course\" Target=\"Courses\" />");
            sb.AppendLine("        </EntitySet>");
            sb.AppendLine("      </EntityContainer>");
            
            sb.AppendLine("    </Schema>");
            sb.AppendLine("  </edmx:DataServices>");
            sb.AppendLine("</edmx:Edmx>");
            
            return sb.ToString();
        }
    }
}
