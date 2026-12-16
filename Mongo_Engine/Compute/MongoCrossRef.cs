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

        [Description("Creates a MongoDB $lookup aggregation stage that performs a cross-reference join between the current collection and another collection, \n" +
            "matching on shared field names and projecting specified fields from the joined documents.")]
        [Input("otherColl", "The name of the other MongoDB collection to join with.")]
        [Input("props2Match", "List of field names that must match between the two collections.")]
        [Input("props2Return", "List of field names from the joined collection to include in the output.")]
        [Input("ouputname", "The name of the output field in the result document that will hold the joined documents.")]
        [Output("mongoExpression", "A MongoDB $lookup aggregation stage string.")]
        public static string MongoCrossRef(string otherColl, List<string> props2Match, List<string> props2Return, string ouputname)
        {
            //example mongo expression (4 main parts):
            //{$lookup: {from: "Sections Database",               let: { a: "$Bar_Number" },                 pipeline: [{$match: {$expr: {$and: [{$eq: [ "$Bar_Number",  "$$a" ] }]}}}, {project}],                 as: "holidays"}}])
            //           --What collection we cross refing--    ==common variables between both colls==     ******pipline operations to do on the second collectoin**********************        %%%%return result under what property%%%%%

            string mongoExpressionA = "{$lookup: {from: \"";
            string mongoExpressionB = "\", let: {";
            string letstatement = "";
            string mongoExpressionC = "}, pipeline: [{$match: {$expr: {$and: [";
            string equalitystatement = "";
            string mongoExpressionD = " ] } } }, ";
            string projectquery = "";
            string mongoExpressionE = " ], as: \"";
            string mongoExpressionF = "\"}}";

            //let: { a: "$Bar_Number", b: "$Force_Position" }
            foreach (object x in props2Match)
            {
                letstatement = letstatement + ", " + "othercollections_" +x+ ": \"$"+x+"\"";
            }

            //pipeline: [{$match: {$expr: {$and: [{$eq: [ "$Bar_Number",  "$$a" ] }]}}}, {project}],
            //------------------------------------                                -----           -
            foreach (string x in props2Match)
            {
                equalitystatement = equalitystatement + ", {$eq: [" + "\"$" + x + "\" , \"$$" + "othercollections_" + x + "\"]}";
            }

            //pipeline: [{$match: {$expr: {$and: [{$eq: [ "$Bar_Number",  "$$a" ] }]}}}, {project}],
            //---------------------------------------------------------------------------         -          
            projectquery = Mongo.Compute.MongoProject(props2Return);

            string aggregatecommand = mongoExpressionA + otherColl + mongoExpressionB + letstatement.Trim(',') + mongoExpressionC + equalitystatement.Trim(',') + mongoExpressionD + projectquery + mongoExpressionE + ouputname + mongoExpressionF;
            return aggregatecommand;
        }

        /***************************************************/
    }
}







