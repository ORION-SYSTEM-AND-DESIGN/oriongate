using Dapper;

namespace OrionGate.DBL.Extensions
{
    public static class DbExtension
    {
        public static DynamicParameters Rename(this DynamicParameters parameters, int dbType)
        {
            //--- Change names for oracle parameters
            if (dbType == 2)
            {
                DynamicParameters newParameters = new DynamicParameters();
                foreach (var prm in parameters.ParameterNames)
                {
                    newParameters.Add("p_" + prm, parameters.Get<object>(prm));
                }

                return newParameters;
            }

            return parameters;
        }
    }
}
