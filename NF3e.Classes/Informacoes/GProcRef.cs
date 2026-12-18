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
using NF3e.Classes.Flags;
using NF3e.Classes.Formatacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#234 - gProcRef - Grupo de processo referenciado.</summary>
    [Serializable]
    public class GProcRef
    {
        /// <summary>#235 - vItem - Valor unitário do item (TDec_1302_1310)</summary>
        [XmlIgnore]
        public decimal vItem { get; set; }

        /// <summary>Proxy de serialização de <see cref="vItem"/>.</summary>
        [XmlElement("vItem")]
        public string ProxyvItem
        {
            get { return FormatacaoDecimal.Formatar(vItem, 2, 10, "vItem"); }
            set { vItem = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#236 - qFaturada - Quantidade faturada (TDec_1100_1104)</summary>
        [XmlIgnore]
        public decimal qFaturada { get; set; }

        /// <summary>Proxy de serialização de <see cref="qFaturada"/>.</summary>
        [XmlElement("qFaturada")]
        public string ProxyqFaturada
        {
            get { return FormatacaoDecimal.Formatar(qFaturada, 2, 4, "qFaturada"); }
            set { qFaturada = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#237 - vProd - Valor total do item (TDec_1302_1310)</summary>
        [XmlIgnore]
        public decimal vProd { get; set; }

        /// <summary>Proxy de serialização de <see cref="vProd"/>.</summary>
        [XmlElement("vProd")]
        public string ProxyvProd
        {
            get { return FormatacaoDecimal.Formatar(vProd, 2, 10, "vProd"); }
            set { vProd = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#238 - indDevolucao - Indicador de devolução (opcional)</summary>
        [XmlElement("indDevolucao")]
        public IndicadorSimNF3e? indDevolucao { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="indDevolucao"/> deve ser serializado.</summary>
        public bool indDevolucaoSpecified { get { return indDevolucao.HasValue; } }

        /// <summary>#239 - vBC - Valor da BC do ICMS (opcional)</summary>
        [XmlIgnore]
        public decimal? vBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBC"/>.</summary>
        [XmlElement("vBC")]
        public string ProxyvBC
        {
            get { return FormatacaoDecimal.Formatar(vBC, 2, 2, "vBC"); }
            set { vBC = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#240 - pICMS - Alíquota do ICMS (opcional)</summary>
        [XmlIgnore]
        public decimal? pICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMS"/>.</summary>
        [XmlElement("pICMS")]
        public string ProxypICMS
        {
            get { return FormatacaoDecimal.Formatar(pICMS, 2, 2, "pICMS"); }
            set { pICMS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#241 - vICMS - Valor do ICMS (opcional)</summary>
        [XmlIgnore]
        public decimal? vICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMS"/>.</summary>
        [XmlElement("vICMS")]
        public string ProxyvICMS
        {
            get { return FormatacaoDecimal.Formatar(vICMS, 2, 2, "vICMS"); }
            set { vICMS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>pFCP - Percentual do FCP (sequência opcional com vFCP)</summary>
        [XmlIgnore]
        public decimal? pFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="pFCP"/>.</summary>
        [XmlElement("pFCP")]
        public string ProxypFCP
        {
            get { return FormatacaoDecimal.Formatar(pFCP, 2, 4, "pFCP"); }
            set { pFCP = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vFCP - Valor do FCP</summary>
        [XmlIgnore]
        public decimal? vFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCP"/>.</summary>
        [XmlElement("vFCP")]
        public string ProxyvFCP
        {
            get { return FormatacaoDecimal.Formatar(vFCP, 2, 2, "vFCP"); }
            set { vFCP = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vBCST - Valor da BC do ICMS ST (sequência opcional com pICMSST e vICMSST)</summary>
        [XmlIgnore]
        public decimal? vBCST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCST"/>.</summary>
        [XmlElement("vBCST")]
        public string ProxyvBCST
        {
            get { return FormatacaoDecimal.Formatar(vBCST, 2, 2, "vBCST"); }
            set { vBCST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>pICMSST - Alíquota do ICMS ST</summary>
        [XmlIgnore]
        public decimal? pICMSST { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMSST"/>.</summary>
        [XmlElement("pICMSST")]
        public string ProxypICMSST
        {
            get { return FormatacaoDecimal.Formatar(pICMSST, 2, 2, "pICMSST"); }
            set { pICMSST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vICMSST - Valor do ICMS ST</summary>
        [XmlIgnore]
        public decimal? vICMSST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSST"/>.</summary>
        [XmlElement("vICMSST")]
        public string ProxyvICMSST
        {
            get { return FormatacaoDecimal.Formatar(vICMSST, 2, 2, "vICMSST"); }
            set { vICMSST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>pFCPST - Percentual do FCP ST (sequência opcional com vFCPST)</summary>
        [XmlIgnore]
        public decimal? pFCPST { get; set; }

        /// <summary>Proxy de serialização de <see cref="pFCPST"/>.</summary>
        [XmlElement("pFCPST")]
        public string ProxypFCPST
        {
            get { return FormatacaoDecimal.Formatar(pFCPST, 2, 4, "pFCPST"); }
            set { pFCPST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vFCPST - Valor do FCP ST</summary>
        [XmlIgnore]
        public decimal? vFCPST { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCPST"/>.</summary>
        [XmlElement("vFCPST")]
        public string ProxyvFCPST
        {
            get { return FormatacaoDecimal.Formatar(vFCPST, 2, 2, "vFCPST"); }
            set { vFCPST = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vPIS - Valor do PIS (opcional)</summary>
        [XmlIgnore]
        public decimal? vPIS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPIS"/>.</summary>
        [XmlElement("vPIS")]
        public string ProxyvPIS
        {
            get { return FormatacaoDecimal.Formatar(vPIS, 2, 2, "vPIS"); }
            set { vPIS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vPISEfet - Valor do PIS efetivo (opcional)</summary>
        [XmlIgnore]
        public decimal? vPISEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vPISEfet"/>.</summary>
        [XmlElement("vPISEfet")]
        public string ProxyvPISEfet
        {
            get { return FormatacaoDecimal.Formatar(vPISEfet, 2, 2, "vPISEfet"); }
            set { vPISEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#243 - vCOFINS - Valor da COFINS (opcional)</summary>
        [XmlIgnore]
        public decimal? vCOFINS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINS"/>.</summary>
        [XmlElement("vCOFINS")]
        public string ProxyvCOFINS
        {
            get { return FormatacaoDecimal.Formatar(vCOFINS, 2, 2, "vCOFINS"); }
            set { vCOFINS = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vCOFINSEfet - Valor da COFINS efetiva (opcional)</summary>
        [XmlIgnore]
        public decimal? vCOFINSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINSEfet"/>.</summary>
        [XmlElement("vCOFINSEfet")]
        public string ProxyvCOFINSEfet
        {
            get { return FormatacaoDecimal.Formatar(vCOFINSEfet, 2, 2, "vCOFINSEfet"); }
            set { vCOFINSEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>gIBSCBS - Valores de IBS e CBS do processo referenciado (opcional; NT 2026.004 v1.02, seção 5) (ver <see cref="GIBSCBSProcRef"/>)</summary>
        [XmlElement("gIBSCBS")]
        public GIBSCBSProcRef gIBSCBS { get; set; }

        /// <summary>#244 - gProc - Grupo de processos (1-10) (ver <see cref="GProcNF3e"/>)</summary>
        [XmlElement("gProc")]
        public List<GProcNF3e> gProc { get; set; }
    }
}
