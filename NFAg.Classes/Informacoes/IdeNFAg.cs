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
using System;
using System.Globalization;
using System.Xml.Serialization;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using NFAg.Classes.Flags;
using NFAg.Classes.Tributacao;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#4 - ide - Identificação da NFAg (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class IdeNFAg
    {
        /// <summary>#5 - cUF - Código da UF do emitente da NFAg (tabela do IBGE)</summary>
        [XmlElement("cUF")]
        public Estado cUF { get; set; }

        /// <summary>#6 - tpAmb - Tipo do ambiente: 1 - Produção; 2 - Homologação</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>#7 - mod - Modelo da NFAg: utilizar o código 75 (ModeloDocumento.NFAg)</summary>
        [XmlElement("mod")]
        public ModeloDocumento mod { get; set; }

        /// <summary>#8 - serie - Série do documento fiscal (0 a 999; informar zero para série única)</summary>
        [XmlElement("serie")]
        public int serie { get; set; }

        /// <summary>#9 - nNF - Número do documento fiscal (1 a 999999999)</summary>
        [XmlElement("nNF")]
        public int nNF { get; set; }

        /// <summary>#10 - cNF - Código numérico que compõe a chave de acesso (7 dígitos, código aleatório gerado pelo emitente)</summary>
        [XmlElement("cNF")]
        public string cNF { get; set; }

        /// <summary>#11 - cDV - Dígito verificador da chave de acesso (módulo 11, base 2 a 9; MOC Visão Geral 1.00l, §7.4)</summary>
        [XmlElement("cDV")]
        public int cDV { get; set; }

        /// <summary>#12 - dhEmi - Data e hora de emissão do documento fiscal (TDateTimeUTC: AAAA-MM-DDTHH:MM:SS TZD)</summary>
        [XmlIgnore]
        public DateTimeOffset dhEmi { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhEmi"/>.</summary>
        [XmlElement("dhEmi")]
        public string ProxydhEmi
        {
            get { return dhEmi.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture); }
            set { dhEmi = DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>#13 - tpEmis - Forma de emissão: 1 - Normal; 2 - Contingência off-line</summary>
        [XmlElement("tpEmis")]
        public TipoEmissaoNFAg tpEmis { get; set; }

        /// <summary>#14 - nSiteAutoriz - Número do site do autorizador de recepção da NFAg (0 quando o autorizador tem site único)</summary>
        [XmlElement("nSiteAutoriz")]
        public int nSiteAutoriz { get; set; }

        /// <summary>#15 - cMunFG - Código do município de ocorrência do fato gerador (tabela do IBGE)</summary>
        [XmlElement("cMunFG")]
        public string cMunFG { get; set; }

        /// <summary>#16 - finNFAg - Finalidade de emissão: 0 - Normal; 3 - Substituição</summary>
        [XmlElement("finNFAg")]
        public FinalidadeNFAg finNFAg { get; set; }

        /// <summary>#17 - tpFat - Tipo de faturamento: 1 - Normal; 2 - Por terceiro; 3 - Conjunto; 4 - Agregado; 5 - Agregador (4 e 5: NT 2026.004 v1.02, seção 8)</summary>
        [XmlElement("tpFat")]
        public TipoFaturamentoNFAg tpFat { get; set; }

        /// <summary>#18 - verProc - Versão do processo de emissão (1-20)</summary>
        [XmlElement("verProc")]
        public string verProc { get; set; }

        /// <summary>#20 - dhCont - Data e hora da entrada em contingência (sequência opcional com xJust; informar somente para tpEmis = 2)</summary>
        [XmlIgnore]
        public DateTimeOffset? dhCont { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhCont"/>.</summary>
        [XmlElement("dhCont")]
        public string ProxydhCont
        {
            get { return dhCont.HasValue ? dhCont.Value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture) : null; }
            set { dhCont = string.IsNullOrWhiteSpace(value) ? (DateTimeOffset?)null : DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>#21 - xJust - Justificativa da entrada em contingência (15-256; obrigatória junto com dhCont)</summary>
        [XmlElement("xJust")]
        public string xJust { get; set; }

        /// <summary>#22 - gCompraGov - Grupo de compras governamentais (TCompraGovReduzido; opcional) (ver <see cref="CompraGovReduzido"/>)</summary>
        [XmlElement("gCompraGov")]
        public CompraGovReduzido gCompraGov { get; set; }

        /// <summary>tpPagAnt - Tipo pagamento ou pagamento antecipado (TPagAnt; opcional; NT 2026.002 v1.00, seção 6)</summary>
        [XmlElement("tpPagAnt")]
        public TipoPagamentoAntecipadoNFAg? tpPagAnt { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpPagAnt"/> deve ser serializado.</summary>
        public bool tpPagAntSpecified { get { return tpPagAnt.HasValue; } }
    }
}
