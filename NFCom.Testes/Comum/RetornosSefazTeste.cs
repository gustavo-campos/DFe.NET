/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/

namespace NFCom.Testes.Comum;

/// <summary>
/// Retornos dos webservices da NFCom usados como fixtures. Os marcados como "real" foram devolvidos pelos
/// ambientes de homologação de MG e da SVRS em 15/12/2026; os demais são montados no formato do XSD.
/// </summary>
internal static class RetornosSefazTeste
{
    /// <summary>Real: retConsStatServNFCom de MG (homologação), com dhRetorno.</summary>
    public const string StatusServicoMg =
        "<retConsStatServNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>W-1.11.14</verAplic><cStat>107</cStat><xMotivo>Serviço em Operação</xMotivo><cUF>31</cUF><dhRecbto>2026-12-15T09:35:12-03:00</dhRecbto><tMed>0</tMed><dhRetorno>2026-12-15T09:35:12-03:00</dhRetorno></retConsStatServNFCom>";

    /// <summary>Real: retConsStatServNFCom da SVRS (homologação), sem dhRetorno e com espaço ao final do xMotivo.</summary>
    public const string StatusServicoSvrs =
        "<retConsStatServNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS20240708154558</verAplic><cStat>107</cStat><xMotivo>Serviço em Operação </xMotivo><cUF>43</cUF><dhRecbto>2026-12-15T09:35:13-03:00</dhRecbto><tMed>1</tMed></retConsStatServNFCom>";

    /// <summary>Chave da NFCom do retorno real de rejeição de MG.</summary>
    public const string ChaveRejeicaoMg = "31261208698543000136620018973381901027711979";

    /// <summary>Real: retNFCom de MG (homologação) com rejeição 231.</summary>
    public const string RejeicaoMg231 =
        "<retNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" xmlns:ns0=\"http://www.w3.org/2000/09/xmldsig#\" versao=\"1.00\"><tpAmb>2</tpAmb><cUF>31</cUF><verAplic>W-1.11.14</verAplic><cStat>231</cStat><xMotivo>Rejeição: IE do emitente não vinculada ao CNPJ</xMotivo><protNFCom versao=\"1.00\"><infProt><tpAmb>2</tpAmb><verAplic>W-1.11.14</verAplic><chNFCom>31261208698543000136620018973381901027711979</chNFCom><dhRecbto>2026-12-15T09:36:31-03:00</dhRecbto><digVal>2FJZQCV9wYNPoBhgq/ud6AL6o20=</digVal><cStat>231</cStat><xMotivo>Rejeição: IE do emitente não vinculada ao CNPJ</xMotivo></infProt></protNFCom></retNFCom>";

    /// <summary>Protocolo de autorização usado nos retornos montados.</summary>
    public const string NumeroProtocolo = "3312600000000001";

    /// <summary>Monta um retNFCom com protocolo para a chave e o cStat informados (formato do retorno real de MG).</summary>
    /// <param name="chave">Chave da NFCom.</param>
    /// <param name="cStat">cStat do protocolo e do lote.</param>
    /// <param name="xMotivo">Motivo.</param>
    /// <returns>O XML do retNFCom.</returns>
    public static string RetNFCom(string chave, int cStat = 100, string xMotivo = "Autorizado o uso da NFCom")
    {
        return "<retNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><cUF>43</cUF><verAplic>RS20240708154558</verAplic>"
             + "<cStat>" + cStat + "</cStat><xMotivo>" + xMotivo + "</xMotivo><protNFCom versao=\"1.00\"><infProt><tpAmb>2</tpAmb><verAplic>RS20240708154558</verAplic>"
             + "<chNFCom>" + chave + "</chNFCom><dhRecbto>2026-12-15T10:31:00-03:00</dhRecbto><nProt>" + NumeroProtocolo + "</nProt><digVal>2FJZQCV9wYNPoBhgq/ud6AL6o20=</digVal>"
             + "<cStat>" + cStat + "</cStat><xMotivo>" + xMotivo + "</xMotivo></infProt></protNFCom></retNFCom>";
    }

    /// <summary>Monta um retEventoNFCom para a chave, o tipo de evento e o cStat informados.</summary>
    /// <param name="chave">Chave da NFCom.</param>
    /// <param name="cStat">cStat do registro do evento.</param>
    /// <param name="tpEvento">Código do tipo de evento.</param>
    /// <param name="cOrgao">Órgão que registrou o evento.</param>
    /// <returns>O XML do retEventoNFCom.</returns>
    public static string RetEventoNFCom(string chave, int cStat = 135, string tpEvento = "110111", string cOrgao = "43")
    {
        var registrado = cStat == 134 || cStat == 135 || cStat == 136;
        var motivo = registrado ? "Evento registrado e vinculado a NFCom" : "Rejeição: Prazo de cancelamento superior ao previsto na legislação";
        return "<retEventoNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><infEvento><tpAmb>2</tpAmb><verAplic>RS20240708154558</verAplic>"
             + "<cOrgao>" + cOrgao + "</cOrgao><cStat>" + cStat + "</cStat><xMotivo>" + motivo + "</xMotivo><chNFCom>" + chave + "</chNFCom><tpEvento>" + tpEvento + "</tpEvento>"
             + (registrado ? "<xEvento>Cancelamento</xEvento><nSeqEvento>1</nSeqEvento><dhRegEvento>2026-12-15T11:00:00-03:00</dhRegEvento><nProt>3312600000000002</nProt>" : string.Empty)
             + "</infEvento></retEventoNFCom>";
    }
}
