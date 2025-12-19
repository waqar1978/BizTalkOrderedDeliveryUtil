namespace BizTalk_Server_Project1 {
    
    
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"BizTalk_Server_Project1.InputSchema", typeof(BizTalk_Server_Project1.InputSchema))]
    [Microsoft.XLANGs.BaseTypes.SchemaReference(@"BizTalk_Server_Project1.SP_OrderedDeliveryTestSchema+SP_OrderedDeliveryTest", typeof(BizTalk_Server_Project1.SP_OrderedDeliveryTestSchema.SP_OrderedDeliveryTest))]
    public sealed class OrderedDelivery_2_SPSchema : Microsoft.XLANGs.BaseTypes.TransformBase {
        
        private const string _strMap = @"<?xml version=""1.0"" encoding=""UTF-16""?>
<xsl:stylesheet xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"" xmlns:msxsl=""urn:schemas-microsoft-com:xslt"" xmlns:var=""http://schemas.microsoft.com/BizTalk/2003/var"" exclude-result-prefixes=""msxsl var s0"" version=""1.0"" xmlns:s0=""http://BizTalk_Server_Project1.InputSchema"" xmlns:ns0=""http://schemas.microsoft.com/Sql/2008/05/TypedProcedures/dbo"">
  <xsl:output omit-xml-declaration=""yes"" method=""xml"" version=""1.0"" />
  <xsl:template match=""/"">
    <xsl:apply-templates select=""/s0:OrderedDeliveryTest"" />
  </xsl:template>
  <xsl:template match=""/s0:OrderedDeliveryTest"">
    <ns0:SP_OrderedDeliveryTest>
      <ns0:ITMI_INTEGRATION_NAME>
        <xsl:value-of select=""AppCode/text()"" />
      </ns0:ITMI_INTEGRATION_NAME>
      <ns0:ITMI_OrderDeliveryTestCol>
        <xsl:value-of select=""TestCol/text()"" />
      </ns0:ITMI_OrderDeliveryTestCol>
      <xsl:value-of select=""./text()"" />
    </ns0:SP_OrderedDeliveryTest>
  </xsl:template>
</xsl:stylesheet>";
        
        private const string _strArgList = @"<ExtensionObjects />";
        
        private const string _strSrcSchemasList0 = @"BizTalk_Server_Project1.InputSchema";
        
        private const string _strTrgSchemasList0 = @"BizTalk_Server_Project1.SP_OrderedDeliveryTestSchema+SP_OrderedDeliveryTest";
        
        public override string XmlContent {
            get {
                return _strMap;
            }
        }
        
        public override string XsltArgumentListContent {
            get {
                return _strArgList;
            }
        }
        
        public override string[] SourceSchemas {
            get {
                string[] _SrcSchemas = new string [1];
                _SrcSchemas[0] = @"BizTalk_Server_Project1.InputSchema";
                return _SrcSchemas;
            }
        }
        
        public override string[] TargetSchemas {
            get {
                string[] _TrgSchemas = new string [1];
                _TrgSchemas[0] = @"BizTalk_Server_Project1.SP_OrderedDeliveryTestSchema+SP_OrderedDeliveryTest";
                return _TrgSchemas;
            }
        }
    }
}
