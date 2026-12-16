/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.Engine;
using BH.Engine.Geometry;
using BH.Engine.Units;
using BH.oM.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BH.Adapter.SAP2000
{
    public static partial class Convert
    {   
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        public static Vector ToPanelLocalXAxis(Vector normal, double orientationAngle)
        {
            Vector locYref;

            if (BH.Engine.Geometry.Query.IsParallel(normal, Vector.ZAxis)!=0)
            {
                //Vector is paralell to z-axis
                locYref = Vector.YAxis;
            }
            else
            {
                //Vector is not paralell to z-axis
                locYref = Vector.ZAxis.Project(new Plane { Normal = normal });
            }

            Vector localXref = locYref.CrossProduct(normal);

            return localXref.Rotate(Engine.Units.Convert.FromDegree(orientationAngle), normal);
        }

        /***************************************************/

    }
}







