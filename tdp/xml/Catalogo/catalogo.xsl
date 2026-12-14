<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE xsl:stylesheet>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="UTF-8" doctype-system="about:legacy-compat"/>

  <xsl:template match="/">
    <html lang="it">
      <head>
        <title>Catalogo della Biblioteca Scolastica</title>
        <style>
          body { font-family: Arial, sans-serif; margin: 30px; color: #222; }
          h1 { text-align: center; color: #1f3a5f; }
          h2 { text-align: center; color: #555; font-weight: normal; }
          table { width: 100%; border-collapse: collapse; }
          th, td { border: 1px solid #999; padding: 8px 12px; text-align: left; }
          thead th { background: #1f3a5f; color: white; font-weight: bold; }
          tbody tr:nth-child(even) { background: #e8eef5; }
          .riepilogo { margin-top: 20px; font-weight: bold; }
        </style>
      </head>
      <body>
        <h1>Catalogo della Biblioteca Scolastica</h1>
        <h2>ITIS</h2>
        <table>
          <thead>
            <tr>
              <th>ISBN</th><th>Titolo</th><th>Autore</th><th>Nazionalità</th>
              <th>Anno</th><th>Editore</th><th>Genere</th><th>Copie</th>
            </tr>
          </thead>
          <tbody>
            <xsl:for-each select="catalogo/libro">
              <xsl:sort select="annoPubblicazione" data-type="number" order="ascending"/>
              <tr>
                <td><xsl:value-of select="@isbn"/></td>
                <td><xsl:value-of select="titolo"/></td>
                <td><xsl:value-of select="autore"/></td>
                <td>
                  <xsl:choose>
                    <xsl:when test="autore/@nazionalita"><xsl:value-of select="autore/@nazionalita"/></xsl:when>
                    <xsl:otherwise>Non specificata</xsl:otherwise>
                  </xsl:choose>
                </td>
                <td><xsl:value-of select="annoPubblicazione"/></td>
                <td><xsl:value-of select="editore"/></td>
                <td>
                  <xsl:choose>
                    <xsl:when test="genere"><xsl:value-of select="genere"/></xsl:when>
                    <xsl:otherwise>N/D</xsl:otherwise>
                  </xsl:choose>
                </td>
                <td><xsl:value-of select="copieDisponibili"/></td>
              </tr>
            </xsl:for-each>
          </tbody>
        </table>
        <p class="riepilogo">
          Totale libri: <xsl:value-of select="count(catalogo/libro)"/> -
          Totale copie disponibili: <xsl:value-of select="sum(catalogo/libro/copieDisponibili)"/>
        </p>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>