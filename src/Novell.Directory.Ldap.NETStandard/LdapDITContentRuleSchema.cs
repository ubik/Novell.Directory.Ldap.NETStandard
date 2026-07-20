/******************************************************************************
* The MIT License
* Copyright (c) 2003 Novell Inc.  www.novell.com
*
* Permission is hereby granted, free of charge, to any person obtaining  a copy
* of this software and associated documentation files (the Software), to deal
* in the Software without restriction, including  without limitation the rights
* to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
* copies of the Software, and to  permit persons to whom the Software is
* furnished to do so, subject to the following conditions:
*
* The above copyright notice and this permission notice shall be included in
* all copies or substantial portions of the Software.
*
* THE SOFTWARE IS PROVIDED AS IS, WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
* IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
* FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
* AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
* LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
* OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
* SOFTWARE.
*******************************************************************************/

//
// Novell.Directory.Ldap.LdapDITContentRuleSchema.cs
//
// Author:
//   Sunil Kumar (Sunilk@novell.com)
//
// (C) 2003 Novell, Inc (http://www.novell.com)
//

using System.Collections;
using System.IO;
using System.Text;
using Novell.Directory.Ldap.Utilclass;

namespace Novell.Directory.Ldap
{
    /// <summary>
    ///     Represents a DIT (Directory Information Tree) content rule
    ///     in a directory schema.
    ///     The LdapDITContentRuleSchema class is used to discover or modify
    ///     additional auxiliary classes, mandatory and optional attributes, and
    ///     restricted attributes in effect for an object class.
    /// </summary>
    public class LdapDitContentRuleSchema : LdapSchemaElement
    {
        /// <summary>
        ///     Constructs a DIT content rule for adding to or deleting from the
        ///     schema.
        /// </summary>
        /// <param name="names">
        ///     The names of the content rule.
        /// </param>
        /// <param name="oid">
        ///     The unique object identifier of the content rule -
        ///     in dotted numerical format.
        /// </param>
        /// <param name="description">
        ///     The optional description of the content rule.
        /// </param>
        /// <param name="obsolete">
        ///     True if the content rule is obsolete.
        /// </param>
        /// <param name="auxiliary">
        ///     A list of auxiliary object classes allowed for
        ///     an entry to which this content rule applies.
        ///     These may either be specified by name or
        ///     numeric oid.
        /// </param>
        /// <param name="required">
        ///     A list of attributes that an entry
        ///     to which this content rule applies must
        ///     contain in addition to its normal set of
        ///     mandatory attributes. These attributes may be
        ///     specified by either name or numeric oid.
        /// </param>
        /// <param name="optional">
        ///     A list of attributes that an entry
        ///     to which this content rule applies may contain
        ///     in addition to its normal set of optional
        ///     attributes. These attributes may be specified by
        ///     either name or numeric oid.
        /// </param>
        /// <param name="precluded">
        ///     A list, consisting of a subset of the optional
        ///     attributes of the structural and
        ///     auxiliary object classes which are precluded
        ///     from an entry to which this content rule
        ///     applies. These may be specified by either name
        ///     or numeric oid.
        /// </param>
        public LdapDitContentRuleSchema(string[] names, string oid, string description, bool obsolete,
            string[] auxiliary, string[] required, string[] optional, string[] precluded)
            : base(LdapSchema.SchemaTypeNames[LdapSchema.Ditcontent])
        {
            this.names = [.. names];
            Oid = oid;
            Description = description;
            Obsolete = obsolete;
            AuxiliaryClasses = auxiliary;
            RequiredAttributes = required;
            OptionalAttributes = optional;
            PrecludedAttributes = precluded;
            Value = FormatString();
        }

        /// <summary>
        ///     Constructs a DIT content rule from the raw string value returned from a
        ///     schema query for dITContentRules.
        /// </summary>
        /// <param name="raw">
        ///     The raw string value returned from a schema query
        ///     for content rules.
        /// </param>
        public LdapDitContentRuleSchema(string raw)
            : base(LdapSchema.SchemaTypeNames[LdapSchema.Ditcontent])
        {
            Obsolete = false;
            try
            {
                var parser = new SchemaParser(raw);

                if (parser.Names != null)
                {
                    names = [.. parser.Names];
                }

                if (parser.Id != null)
                {
                    Oid = parser.Id;
                }

                if (parser.Description != null)
                {
                    Description = parser.Description;
                }

                if (parser.Auxiliary != null)
                {
                    AuxiliaryClasses = [.. parser.Auxiliary];
                }

                if (parser.Required != null)
                {
                    RequiredAttributes = [.. parser.Required];
                }

                if (parser.Optional != null)
                {
                    OptionalAttributes = [.. parser.Optional];
                }

                if (parser.Precluded != null)
                {
                    PrecludedAttributes = [.. parser.Precluded];
                }

                Obsolete = parser.Obsolete;
                var qualifiers = parser.Qualifiers;
                while (qualifiers.MoveNext())
                {
                    var attrQualifier = (AttributeQualifier)qualifiers.Current;
                    SetQualifier(attrQualifier.Name, attrQualifier.Values);
                }

                Value = FormatString();
            }
            catch (IOException)
            {
            }
        }

        /// <summary>
        ///     Returns the list of allowed auxiliary classes.
        /// </summary>
        /// <returns>
        ///     The list of allowed auxiliary classes.
        /// </returns>
        public string[] AuxiliaryClasses { get; } = [string.Empty];

        /// <summary>
        ///     Returns the list of additional required attributes for an entry
        ///     controlled by this content rule.
        /// </summary>
        /// <returns>
        ///     The list of additional required attributes.
        /// </returns>
        public string[] RequiredAttributes { get; } = [string.Empty];

        /// <summary>
        ///     Returns the list of additional optional attributes for an entry
        ///     controlled by this content rule.
        /// </summary>
        /// <returns>
        ///     The list of additional optional attributes.
        /// </returns>
        public string[] OptionalAttributes { get; } = [string.Empty];

        /// <summary>
        ///     Returns the list of precluded attributes for an entry controlled by
        ///     this content rule.
        /// </summary>
        /// <returns>
        ///     The list of precluded attributes.
        /// </returns>
        public string[] PrecludedAttributes { get; } = [string.Empty];

        /// <summary>
        ///     Returns a string in a format suitable for directly adding to a
        ///     directory, as a value of the particular schema element class.
        /// </summary>
        /// <returns>
        ///     A string representation of the class' definition.
        /// </returns>
        protected override string FormatString()
        {
            var valueBuffer = new StringBuilder("( ");

            if (Id != null)
            {
                valueBuffer.Append(Id);
            }

            if (Names != null)
            {
                valueBuffer.Append(" NAME ");
                if (Names.Length == 1)
                {
                    valueBuffer.Append($"'{Names[0]}'");
                }
                else
                {
                    valueBuffer.Append($"( '{string.Join("' '", Names)}' )");
                }
            }

            if (Description != null)
            {
                valueBuffer.Append($" DESC '{Description}'");
            }

            if (Obsolete)
            {
                valueBuffer.Append(" OBSOLETE");
            }

            if (AuxiliaryClasses != null)
            {
                valueBuffer.Append(" AUX ");
                if (AuxiliaryClasses.Length > 1)
                {
                    valueBuffer.Append($"( {string.Join(" $ ", AuxiliaryClasses)} )");
                }
                else if (AuxiliaryClasses.Length == 1)
                {
                    valueBuffer.Append(AuxiliaryClasses[0]);
                }
            }

            if (RequiredAttributes != null)
            {
                valueBuffer.Append(" MUST ");
                if (RequiredAttributes.Length > 1)
                {
                    valueBuffer.Append($"( {string.Join(" $ ", RequiredAttributes)} )");
                }
                else if (RequiredAttributes.Length == 1)
                {
                    valueBuffer.Append(RequiredAttributes[0]);
                }
            }

            if (OptionalAttributes != null)
            {
                valueBuffer.Append(" MAY ");
                if (OptionalAttributes.Length > 1)
                {
                    valueBuffer.Append($"( {string.Join(" $ ", OptionalAttributes)} )");
                }
                else if (OptionalAttributes.Length == 1)
                {
                    valueBuffer.Append(OptionalAttributes[0]);
                }
            }

            if (PrecludedAttributes != null)
            {
                valueBuffer.Append(" NOT ");
                if (PrecludedAttributes.Length > 1)
                {
                    valueBuffer.Append($"( {string.Join(" $ ", PrecludedAttributes)} )");
                }
                else if (PrecludedAttributes.Length == 1)
                {
                    valueBuffer.Append(PrecludedAttributes[0]);
                }
            }

            if (QualifierNames != null)
            {
                var qualifiers = QualifierNames;
                while (qualifiers.MoveNext())
                {
                    var qualName = (string)qualifiers.Current;
                    valueBuffer.Append($" {qualName} ");
                    var qualValue = GetQualifier(qualName);
                    if (qualValue != null)
                    {
                        if (qualValue.Length > 1)
                        {
                            valueBuffer.Append($"( '{string.Join("' '", qualValue)}' )");
                        }
                        else if (qualValue.Length == 1)
                        {
                            valueBuffer.Append($"'{qualValue[0]}'");
                        }
                    }
                }
            }

            valueBuffer.Append(" )");
            return valueBuffer.ToString();
        }
    }
}
