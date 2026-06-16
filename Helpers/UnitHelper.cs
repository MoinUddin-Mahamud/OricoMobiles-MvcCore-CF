namespace OricoMobiles_MvcCore_CF.Helpers
{
    public static class UnitHelper
    {
        public static List<string> GetUnits()
        {
            return new List<string>
            {
                "pcs",
                "pair",
                "set",
                "dozen",
                "box",
                "roll",
                "meter",
                "yard"
            };
        }
    }
}
