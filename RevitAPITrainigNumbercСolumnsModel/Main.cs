using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Data.Common;

namespace RevitAPITrainigNumbercСolumnsModel
{
    [Transaction(TransactionMode.Manual)]
    public class Main : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;

            IList<Element> columns = new FilteredElementCollector(doc)
                .WherePasses(new ElementMulticategoryFilter(
                    [
                    BuiltInCategory.OST_Columns,
                    BuiltInCategory.OST_StructuralColumns
                    ]))
                .WhereElementIsNotElementType()
                .ToList();

            TaskDialog.Show("Columns count", columns.Count.ToString());

            return Result.Succeeded;
        }
    }
}