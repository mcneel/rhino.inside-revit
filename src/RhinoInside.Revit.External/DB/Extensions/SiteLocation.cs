using System;
using Autodesk.Revit.DB;

namespace RhinoInside.Revit.External.DB.Extensions
{
  public static class SiteLocationExtension
  {
    #region WGS84
    const double SemiMajorAxis = 6378137.0;                     // a [m]
    const double Flattening = 1.0 / 298.257223563;              // f
    const double EccentricitySquared = Flattening * (2.0 - Flattening);
    const double MeanRadius = 6371008.8;                        // R₁ = (2a + b) / 3 [m]
    #endregion

    /// <summary>
    /// Computes where the given geographic location is, on the tangent plane at <paramref name="site"/>.
    /// </summary>
    /// <param name="site">The site location used as reference.</param>
    /// <param name="latitude">Latitude of the location in radians.</param>
    /// <param name="longitude">Longitude of the location in radians.</param>
    /// <returns>
    /// East and North offsets in meters, on the tangent plane at <paramref name="site"/>, and
    /// the horizontal Error in meters of laying that distance flat on the tangent plane.
    /// </returns>
    public static (double East, double North, double Error) GetLocalOffset(this SiteLocation site, double latitude, double longitude)
    {
      return GetLocalOffset(site.Latitude, site.Longitude, latitude, longitude);
    }

    /// <summary>
    /// Computes the East and North offsets from (<paramref name="latitude0"/>, <paramref name="longitude0"/>)
    /// to (<paramref name="latitude1"/>, <paramref name="longitude1"/>) on the WGS84 ellipsoid,
    /// measured on the tangent plane at (<paramref name="latitude0"/>, <paramref name="longitude0"/>).
    /// </summary>
    /// <remarks>
    /// Both locations are considered at zero ellipsoidal height, the vertical component is discarded.
    /// <para>
    /// The returned Error is the difference between the distance along the ground and the
    /// distance on the tangent plane, <c>R · (θ − sin θ) ≈ s³ / 6R²</c>, computed on the mean Earth radius.
    /// </para>
    /// </remarks>
    /// <returns>East, North and Error in meters.</returns>
    static (double East, double North, double Error) GetLocalOffset
    (
      double latitude0, double longitude0,
      double latitude1, double longitude1
    )
    {
      // Geodetic → ECEF
      var p0 = ToECEF(latitude0, longitude0);
      var p1 = ToECEF(latitude1, longitude1);
      var dx = p1.X - p0.X;
      var dy = p1.Y - p0.Y;
      var dz = p1.Z - p0.Z;

      // ECEF → ENU at location 0
      var sinφ = Math.Sin(latitude0); var cosφ = Math.Cos(latitude0);
      var sinλ = Math.Sin(longitude0); var cosλ = Math.Cos(longitude0);

      var east = -sinλ * dx + cosλ * dy;
      var north = -sinφ * cosλ * dx - sinφ * sinλ * dy + cosφ * dz;

      // Central angle (haversine) → flattening error
      var sinΔφ = Math.Sin((latitude1 - latitude0) * 0.5);
      var sinΔλ = Math.Sin((longitude1 - longitude0) * 0.5);
      var h = sinΔφ * sinΔφ + Math.Cos(latitude0) * Math.Cos(latitude1) * sinΔλ * sinΔλ;
      var θ = 2.0 * Math.Asin(Math.Min(1.0, Math.Sqrt(h)));

      // θ − sin θ loses all precision for small angles, use its series there.
      var θ3 = θ * θ * θ;
      var error = MeanRadius * (θ < 1e-2 ? θ3 / 6.0 * (1.0 - θ * θ / 20.0) : θ - Math.Sin(θ));

      return (east, north, error);
    }

    static (double X, double Y, double Z) ToECEF(double latitude, double longitude)
    {
      var sinφ = Math.Sin(latitude);
      var cosφ = Math.Cos(latitude);
      var N = SemiMajorAxis / Math.Sqrt(1.0 - EccentricitySquared * sinφ * sinφ);

      return
      (
        N * cosφ * Math.Cos(longitude),
        N * cosφ * Math.Sin(longitude),
        N * (1.0 - EccentricitySquared) * sinφ
      );
    }
  }
}
