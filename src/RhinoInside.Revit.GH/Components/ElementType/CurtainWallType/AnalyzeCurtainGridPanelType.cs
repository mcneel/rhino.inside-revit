using System;
using Grasshopper.Kernel;
using ARDB = Autodesk.Revit.DB;

namespace RhinoInside.Revit.GH.Components.Walls
{
  using External.DB.Extensions;

  public class AnalyzeCurtainGridPanelType : Component
  {
    public override Guid ComponentGuid => new Guid("6F11977F-7CF3-41F1-8A69-2F4CD7287DEF");
    public override GH_Exposure Exposure => GH_Exposure.quarternary;
    protected override string IconTag => "ACGPT";

    public AnalyzeCurtainGridPanelType() : base
    (
      name: "Analyze Panel Type",
      nickname: "A-PT",
      description: "Analyze given panel type",
      category: "Revit",
      subCategory: "Architecture"
    )
    { }

    protected override void RegisterInputParams(GH_InputParamManager manager)
    {
      manager.AddParameter
      (
        param: new Parameters.ElementType(),
        name: "Panel Type",
        nickname: "PT",
        description: "Panel Type",
        access: GH_ParamAccess.item
      );
    }

    protected override void RegisterOutputParams(GH_OutputParamManager manager)
    {
      manager.AddParameter
      (
        param: new Parameters.Family(),
        name: "Family",
        nickname: "F",
        description: "Panel type family",
        access: GH_ParamAccess.item
      );
      manager.AddNumberParameter
      (
        name: "Offset",
        nickname: "O",
        description: "Panel type offset",
        access: GH_ParamAccess.item
      );
      manager.AddNumberParameter
      (
        name: "Thickness",
        nickname: "T",
        description: "Panel type thickness",
        access: GH_ParamAccess.item
      );
    }

    protected override void TrySolveInstance(IGH_DataAccess DA)
    {
      if (!Params.GetData(DA, "Panel Type", out Types.PanelType type, x => x.IsValid))
        return;

      DA.SetData("Family", type.Family);
      DA.SetData("Offset", type.Value.get_Parameter(ARDB.BuiltInParameter.CURTAIN_WALL_SYSPANEL_OFFSET)?.AsGoo());
      DA.SetData("Thickness", type.Value.get_Parameter(ARDB.BuiltInParameter.CURTAIN_WALL_SYSPANEL_THICKNESS)?.AsGoo());
    }
  }
}
