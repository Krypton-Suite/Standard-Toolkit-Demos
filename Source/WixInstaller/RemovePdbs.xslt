<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
xmlns:wix="http://wixtoolset.org/schemas/v4/wxs">
  <xsl:output method="xml" indent="yes" />
  <xsl:template match="@*|node()">
    <xsl:copy>
      <xsl:apply-templates select="@*|node()"/>
    </xsl:copy>
  </xsl:template>
  <xsl:key name="service-search" match="wix:Component[contains(wix:File/@Source, '.pdb')]" use="@Id" />
  <xsl:template match="wix:Component[key('service-search', @Id)]" />
  <xsl:template match="wix:ComponentRef[key('service-search', @Id)]" />
  <!-- Stable id so Package Version can bind !(bind.fileVersion.Krypton.Toolkit.dll). -->
  <xsl:template match="wix:File[substring(@Source, string-length(@Source) - string-length('\Krypton.Toolkit.dll') + 1) = '\Krypton.Toolkit.dll']/@Id">
    <xsl:attribute name="Id">Krypton.Toolkit.dll</xsl:attribute>
  </xsl:template>
</xsl:stylesheet>
