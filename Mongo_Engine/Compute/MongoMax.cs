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

        [Description("Creates a MongoDB $addFields aggregation stage that computes the maximum value of the specified array field and stores it in a new field prefixed with 'max_'.")]
        [Input("mongoArrayName", "The name of the MongoDB document array field to compute the maximum of.")]
        [Output("mongoExpression", "A MongoDB $addFields aggregation stage string containing a $max expression.")]
        public static string MongoMax(string mongoArrayName)
        {
            //example mongo query:
            //{$addFields:      {$sort : { age : -1} }

            string outputquery = "";
            string mongoexpressionA = "{$max : \"$";
            string mongoexpressionB = "\"}";
            string maxexpression = mongoexpressionA + mongoArrayName + mongoexpressionB;
            List<object> maxexpressionlist = new List<object>();
            maxexpressionlist.Add(maxexpression);
            string key = "max_" + mongoArrayName;

            outputquery = MongoAddField(key , maxexpressionlist);

            return outputquery;
        }

        /***************************************************/
    }
}







