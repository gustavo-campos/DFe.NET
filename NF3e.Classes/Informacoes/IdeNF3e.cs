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
using NF3e.Classes.Flags;
using NF3e.Classes.Tributacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#4 - ide - Identificação da NF3e.</summary>
    [Serializable]
    public class IdeNF3e
    {
        /// <summary>#5 - cUF - Código da UF do emitente da NF3e (tabela do IBGE)</summary>
        [XmlElement("cUF")]
        public Estado cUF { get; set; }

        /// <summary>#6 - tpAmb - Tipo do Ambiente: 1 - Produção; 2 - Homologação</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>#7 - mod - Modelo da NF3e: utilizar o código 66 (ModeloDocumento.NF3e)</summary>
        [XmlElement("mod")]
        public ModeloDocumento mod { get; set; }

        /// <summary>#8 - serie - Série do documento fiscal (informar zero para série única)</summary>
        [XmlElement("serie")]
        public int serie { get; set; }

        /// <summary>#9 - nNF - Número do documento fiscal (1 a 999999999)</summary>
        [XmlElement("nNF")]
        public int nNF { get; set; }

        /// <summary>#10 - cNF - Código numérico que compõe a Chave de Acesso (7 dígitos, código aleatório gerado pelo emitente)</summary>
        [XmlElement("cNF")]
        public string cNF { get; set; }

        /// <summary>#11 - cDV - Dígito verificador da chave de acesso (módulo 11, base 2 a 9)</summary>
        [XmlElement("cDV")]
        public int cDV { get; set; }

        /// <summary>#12 - dhEmi - Data e hora de emissão do documento fiscal (AAAA-MM-DDTHH:MM:SS TZD)</summary>
        [XmlIgnore]
        public DateTimeOffset dhEmi { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhEmi"/>.</summary>
        [XmlElement("dhEmi")]
        public string ProxydhEmi
        {
            get { return dhEmi.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture); }
            set { dhEmi = DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>#13 - tpEmis - Forma de emissão do Documento Fiscal: 1 - Normal; 2 - Contingência off-line</summary>
        [XmlElement("tpEmis")]
        public TipoEmissaoNF3e tpEmis { get; set; }

        /// <summary>nSiteAutoriz - Identificação do número do Site do Autorizador de recepção da NF3e (0 para site único; 1 a 9)</summary>
        [XmlElement("nSiteAutoriz")]
        public int nSiteAutoriz { get; set; }

        /// <summary>#14 - cMunFG - Código do município de ocorrência do fato gerador (tabela do IBGE)</summary>
        [XmlElement("cMunFG")]
        public string cMunFG { get; set; }

        /// <summary>#15 - finNF3e - Finalidade de emissão da NF3e: 1 - Normal; 2 - Substituição; 3 - Normal com ajuste (descontinuada pela NT 2026.004 v1.02)</summary>
        [XmlElement("finNF3e")]
        public FinalidadeNF3e finNF3e { get; set; }

        /// <summary>#16 - verProc - Versão do processo de emissão (1-20)</summary>
        [XmlElement("verProc")]
        public string verProc { get; set; }

        /// <summary>#17 - dhCont - Data e Hora da entrada em contingência (sequência XML opcional com xJust)</summary>
        [XmlIgnore]
        public DateTimeOffset? dhCont { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhCont"/>.</summary>
        [XmlElement("dhCont")]
        public string ProxydhCont
        {
            get { return dhCont.HasValue ? dhCont.Value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture) : null; }
            set { dhCont = string.IsNullOrWhiteSpace(value) ? (DateTimeOffset?)null : DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>#18 - xJust - Justificativa da entrada em contingência (15-256; obrigatória junto com dhCont)</summary>
        [XmlElement("xJust")]
        public string xJust { get; set; }

        /// <summary>gCompraGov - Grupo de Compras Governamentais (opcional; NT 2025.001 v1.14a, seção 6) (ver <see cref="CompraGovReduzido"/>)</summary>
        [XmlElement("gCompraGov")]
        public CompraGovReduzido gCompraGov { get; set; }

        /// <summary>tpPagAnt - Tipo Pagamento ou Pagamento Antecipado (opcional; NT 2026.002 v1.01, seção 8)</summary>
        [XmlElement("tpPagAnt")]
        public TipoPagamentoAntecipadoNF3e? tpPagAnt { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpPagAnt"/> deve ser serializado.</summary>
        public bool tpPagAntSpecified { get { return tpPagAnt.HasValue; } }
    }
}
