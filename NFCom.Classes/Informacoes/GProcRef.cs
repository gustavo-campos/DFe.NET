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
using System.Collections.Generic;
using System.Xml.Serialization;
using NFCom.Classes.Flags;
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#179 - gProcRef - Grupo Processo referenciado: preenchido somente quando houver processo judicial ou administrativo que altere valores.</summary>
    [Serializable]
    public class GProcRef
    {
        /// <summary>#180 - vItem - Valor unitário do item sem a influência da decisão judicial/administrativa (TDec_1302_1308)</summary>
        [XmlIgnore]
        public decimal vItem { get; set; }

        /// <summary>Proxy de serialização de <see cref="vItem"/>.</summary>
        [XmlElement("vItem")]
        public string ProxyvItem
        {
            get { return FormatacaoDecimal.Formatar(vItem, 2, 8, "vItem"); }
            set { vItem = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#181 - qFaturada - Quantidade Faturada (TDec_1100_1104)</summary>
        [XmlIgnore]
        public decimal qFaturada { get; set; }

        /// <summary>Proxy de serialização de <see cref="qFaturada"/>.</summary>
        [XmlElement("qFaturada")]
        public string ProxyqFaturada
        {
            get { return FormatacaoDecimal.Formatar(qFaturada, 2, 4, "qFaturada"); }
            set { qFaturada = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#182 - vProd - Valor total do item (TDec_1302_1308)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 8, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#183 - vDesc - Valor do Desconto (TDec_1302Opc; opcional)</summary>
        [XmlIgnore]
        public decimal? vDesc { get; set; }

        /// <summary>Proxy de serialização de <see cref="vDesc"/>.</summary>
        [XmlElement("vDesc")]
        public string ProxyvDesc
        {
            get { return FormatacaoDecimal.Formatar(vDesc, 2, 2, "vDesc"); }
            set { vDesc = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#184 - vOutro - Outras despesas acessórias (TDec_1302Opc; opcional)</summary>
        [XmlIgnore]
        public decimal? vOutro { get; set; }

        /// <summary>Proxy de serialização de <see cref="vOutro"/>.</summary>
        [XmlElement("vOutro")]
        public string ProxyvOutro
        {
            get { return FormatacaoDecimal.Formatar(vOutro, 2, 2, "vOutro"); }
            set { vOutro = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#185 - indDevolucao - Indicador de devolução do valor do item (opcional)</summary>
        [XmlElement("indDevolucao")]
        public IndicadorSimNFCom? indDevolucao { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="indDevolucao"/> deve ser serializado.</summary>
        public bool indDevolucaoSpecified { get { return indDevolucao.HasValue; } }

        /// <summary>#186 - vBC - Valor da BC do ICMS (TDec_1302; opcional)</summary>
        [XmlIgnore]
        public decimal? vBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBC"/>.</summary>
        [XmlElement("vBC")]
        public string ProxyvBC
        {
            get { return FormatacaoDecimal.Formatar(vBC, 2, 2, "vBC"); }
            set { vBC = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#187 - pICMS - Alíquota do ICMS (TDec_0302; opcional)</summary>
        [XmlIgnore]
        public decimal? pICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMS"/>.</summary>
        [XmlElement("pICMS")]
        public string ProxypICMS
        {
            get { return FormatacaoDecimal.Formatar(pICMS, 2, 2, "pICMS"); }
            set { pICMS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#188 - vICMS - Valor do ICMS (TDec_1302; opcional)</summary>
        [XmlIgnore]
        public decimal? vICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMS"/>.</summary>
        [XmlElement("vICMS")]
        public string ProxyvICMS
        {
            get { return FormatacaoDecimal.Formatar(vICMS, 2, 2, "vICMS"); }
            set { vICMS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#189 - vPIS - Valor do PIS (TDec_1302; opcional)</summary>
        [XmlIgnore]
        public decimal? vPIS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPIS"/>.</summary>
        [XmlElement("vPIS")]
        public string ProxyvPIS
        {
            get { return FormatacaoDecimal.Formatar(vPIS, 2, 2, "vPIS"); }
            set { vPIS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#190 - vCOFINS - Valor da COFINS (TDec_1302; opcional)</summary>
        [XmlIgnore]
        public decimal? vCOFINS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINS"/>.</summary>
        [XmlElement("vCOFINS")]
        public string ProxyvCOFINS
        {
            get { return FormatacaoDecimal.Formatar(vCOFINS, 2, 2, "vCOFINS"); }
            set { vCOFINS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vFCP - Valor do Fundo de Combate à Pobreza (FCP) (TDec_1302; opcional; NT 2024.001 v1.01, sem nº no MOC)</summary>
        [XmlIgnore]
        public decimal? vFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCP"/>.</summary>
        [XmlElement("vFCP")]
        public string ProxyvFCP
        {
            get { return FormatacaoDecimal.Formatar(vFCP, 2, 2, "vFCP"); }
            set { vFCP = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>gIBSCBS - Grupo de informações do IBS e CBS a serem considerados sem a aplicação do processo judicial (opcional; NT 2026.004 v1.02 seção 6, sem nº no MOC) (ver <see cref="GIBSCBSProcRef"/>)</summary>
        [XmlElement("gIBSCBS")]
        public GIBSCBSProcRef gIBSCBS { get; set; }

        /// <summary>#191 - gProc - Grupo identificador do Processo (1-10) (ver <see cref="GProc"/>)</summary>
        [XmlElement("gProc")]
        public List<GProc> gProc { get; set; }
    }
}
