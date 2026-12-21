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

using BH.oM.Base.Attributes;
using System.Collections.Generic;
using System.ComponentModel;

namespace BH.Engine.Adapters.Mongo
{
    public static partial class Compute
    {
        /***************************************************/
        /**** Public Methods                            ****/
        /***************************************************/

        [Description("Creates a MongoDB $project aggregation stage that includes only the specified fields in the output documents.")]
        [Input("filter", "List of field names to include in the projection.")]
        [Output("mongoExpression", "A MongoDB $project aggregation stage string.")]
        public static string MongoProject(List<string> filter)
        {
            string aggregatecommand = "";
            string mongoExpressionA = "{$project: {";
            string mongoExpressionB = "";
            string mongoExpressionC = "} }";

            //example mongo query:
            // {$project: { Loadcase: 1, Bar_Number: 1, F_X: 1,M_Y: 1, M_Z: 1, __Key__: 1, Force_Position: 1, isInBarList: {$in: ["$Bar_Number", [19931]]}, isInLoadCaseList: {$in: ["$Loadcase", [1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52,53,54,55,56,57,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,82,83,84,85,86,87,88,89,90,91,92,93,94,95,96,97,98,99,100,101,102]]}}}
            foreach (object x in filter)
            {
                mongoExpressionB = mongoExpressionB + "," + x + ":1";
            }

            aggregatecommand = mongoExpressionA + mongoExpressionB.TrimStart(',') + mongoExpressionC;

            return aggregatecommand;
        }

        /***************************************************/
    }
}








