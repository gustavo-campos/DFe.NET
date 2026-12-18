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
using System.Xml.Serialization;
using NF3e.Classes.Flags;
using NF3e.Classes.Formatacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>ICMS60 - ICMS cobrado anteriormente por substituição tributária (NT 2022.001 / NT 2024.001).</summary>
    [Serializable]
    public class ICMS60
    {
        /// <summary>Cria a instância de <see cref="ICMS60"/> com CST = 60.</summary>
        public ICMS60()
        {
            CST = SituacaoTributariaICMSNF3e.Cst60;
        }

        /// <summary>CST - Classificação tributária: 60</summary>
        [XmlElement("CST")]
        public SituacaoTributariaICMSNF3e CST { get; set; }

        /// <summary>vBCSTRet - Valor da BC do ICMS ST retido (choice: grupo do ST retido | grupo do ICMS efetivo)</summary>
        [XmlIgnore]
        public decimal? vBCSTRet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCSTRet"/>.</summary>
        [XmlElement("vBCSTRet")]
        public string ProxyvBCSTRet
        {
            get { return FormatacaoDecimal.Formatar(vBCSTRet, 2, 2, "vBCSTRet"); }
            set { vBCSTRet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>pICMSSTRet - Alíquota suportada pelo consumidor final (TDec_0302a04Opc)</summary>
        [XmlIgnore]
        public decimal? pICMSSTRet { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMSSTRet"/>.</summary>
        [XmlElement("pICMSSTRet")]
        public string ProxypICMSSTRet
        {
            get { return FormatacaoDecimal.Formatar(pICMSSTRet, 2, 4, "pICMSSTRet"); }
            set { pICMSSTRet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vICMSSubstituto - Valor do ICMS próprio do substituto (opcional)</summary>
        [XmlIgnore]
        public decimal? vICMSSubstituto { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSSubstituto"/>.</summary>
        [XmlElement("vICMSSubstituto")]
        public string ProxyvICMSSubstituto
        {
            get { return FormatacaoDecimal.Formatar(vICMSSubstituto, 2, 2, "vICMSSubstituto"); }
            set { vICMSSubstituto = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vICMSSTRet - Valor do ICMS ST retido</summary>
        [XmlIgnore]
        public decimal? vICMSSTRet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSSTRet"/>.</summary>
        [XmlElement("vICMSSTRet")]
        public string ProxyvICMSSTRet
        {
            get { return FormatacaoDecimal.Formatar(vICMSSTRet, 2, 2, "vICMSSTRet"); }
            set { vICMSSTRet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vBCFCPSTRet - Valor da BC do FCP retido por ST (sequência opcional)</summary>
        [XmlIgnore]
        public decimal? vBCFCPSTRet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCFCPSTRet"/>.</summary>
        [XmlElement("vBCFCPSTRet")]
        public string ProxyvBCFCPSTRet
        {
            get { return FormatacaoDecimal.Formatar(vBCFCPSTRet, 2, 2, "vBCFCPSTRet"); }
            set { vBCFCPSTRet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>pFCPSTRet - Percentual do FCP retido por ST (TDec_0302a04Opc)</summary>
        [XmlIgnore]
        public decimal? pFCPSTRet { get; set; }

        /// <summary>Proxy de serialização de <see cref="pFCPSTRet"/>.</summary>
        [XmlElement("pFCPSTRet")]
        public string ProxypFCPSTRet
        {
            get { return FormatacaoDecimal.Formatar(pFCPSTRet, 2, 4, "pFCPSTRet"); }
            set { pFCPSTRet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vFCPSTRet - Valor do FCP retido por ST</summary>
        [XmlIgnore]
        public decimal? vFCPSTRet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCPSTRet"/>.</summary>
        [XmlElement("vFCPSTRet")]
        public string ProxyvFCPSTRet
        {
            get { return FormatacaoDecimal.Formatar(vFCPSTRet, 2, 2, "vFCPSTRet"); }
            set { vFCPSTRet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>pRedBCEfet - Percentual de redução da BC efetiva (TDec_0302a04Opc; choice: grupo do ICMS efetivo)</summary>
        [XmlIgnore]
        public decimal? pRedBCEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="pRedBCEfet"/>.</summary>
        [XmlElement("pRedBCEfet")]
        public string ProxypRedBCEfet
        {
            get { return FormatacaoDecimal.Formatar(pRedBCEfet, 2, 4, "pRedBCEfet"); }
            set { pRedBCEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vBCEfet - Valor da BC efetiva</summary>
        [XmlIgnore]
        public decimal? vBCEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCEfet"/>.</summary>
        [XmlElement("vBCEfet")]
        public string ProxyvBCEfet
        {
            get { return FormatacaoDecimal.Formatar(vBCEfet, 2, 2, "vBCEfet"); }
            set { vBCEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>pICMSEfet - Alíquota do ICMS efetiva (TDec_0302a04Opc)</summary>
        [XmlIgnore]
        public decimal? pICMSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMSEfet"/>.</summary>
        [XmlElement("pICMSEfet")]
        public string ProxypICMSEfet
        {
            get { return FormatacaoDecimal.Formatar(pICMSEfet, 2, 4, "pICMSEfet"); }
            set { pICMSEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vICMSEfet - Valor do ICMS efetivo</summary>
        [XmlIgnore]
        public decimal? vICMSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSEfet"/>.</summary>
        [XmlElement("vICMSEfet")]
        public string ProxyvICMSEfet
        {
            get { return FormatacaoDecimal.Formatar(vICMSEfet, 2, 2, "vICMSEfet"); }
            set { vICMSEfet = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>vICMSDeson - Valor do ICMS desonerado (sequência opcional com cBenef; NT 2024.001)</summary>
        [XmlIgnore]
        public decimal? vICMSDeson { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSDeson"/>.</summary>
        [XmlElement("vICMSDeson")]
        public string ProxyvICMSDeson
        {
            get { return FormatacaoDecimal.Formatar(vICMSDeson, 2, 2, "vICMSDeson"); }
            set { vICMSDeson = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>cBenef - Código de benefício fiscal na UF (sequência opcional com vICMSDeson; NT 2024.001)</summary>
        [XmlElement("cBenef")]
        public string cBenef { get; set; }
    }
}
