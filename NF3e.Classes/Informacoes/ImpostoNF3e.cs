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
using NF3e.Classes.Tributacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#172 - imposto - Tributos incidentes no produto ou serviço (TImp).</summary>
    [Serializable]
    public class ImpostoNF3e
    {
        /// <summary>#173 - ICMS00 - Tributação normal do ICMS (choice dos grupos ICMS, alternativa a indSemCST) (ver <see cref="ICMS00"/>)</summary>
        [XmlElement("ICMS00")]
        public ICMS00 ICMS00 { get; set; }

        /// <summary>#180 - ICMS10 - Tributação com cobrança do ICMS por substituição tributária (choice dos grupos ICMS) (ver <see cref="ICMS10"/>)</summary>
        [XmlElement("ICMS10")]
        public ICMS10 ICMS10 { get; set; }

        /// <summary>#187 - ICMS20 - Tributação com redução de base de cálculo (choice dos grupos ICMS) (ver <see cref="ICMS20"/>)</summary>
        [XmlElement("ICMS20")]
        public ICMS20 ICMS20 { get; set; }

        /// <summary>#197 - ICMS40 - Isenta / não tributada (choice dos grupos ICMS) (ver <see cref="ICMS40"/>)</summary>
        [XmlElement("ICMS40")]
        public ICMS40 ICMS40 { get; set; }

        /// <summary>#201 - ICMS51 - Diferimento (choice dos grupos ICMS) (ver <see cref="ICMS51"/>)</summary>
        [XmlElement("ICMS51")]
        public ICMS51 ICMS51 { get; set; }

        /// <summary>ICMS60 - ICMS cobrado anteriormente por substituição tributária (choice dos grupos ICMS) (ver <see cref="ICMS60"/>)</summary>
        [XmlElement("ICMS60")]
        public ICMS60 ICMS60 { get; set; }

        /// <summary>#205 - ICMS90 - ICMS outros (choice dos grupos ICMS) (ver <see cref="ICMS90"/>)</summary>
        [XmlElement("ICMS90")]
        public ICMS90 ICMS90 { get; set; }

        /// <summary>gICMSPrevistoPagtoAntecip - ICMS previsto para pagamento antecipado, usado na BC de IBS e CBS (choice dos grupos ICMS; NT 2026.004 v1.02, seção 2) (ver <see cref="GICMSPrevistoPagtoAntecip"/>)</summary>
        [XmlElement("gICMSPrevistoPagtoAntecip")]
        public GICMSPrevistoPagtoAntecip gICMSPrevistoPagtoAntecip { get; set; }

        /// <summary>indSemCST - Sem situação tributária para o ICMS (choice com os grupos ICMS; item não pode ter CFOP)</summary>
        [XmlElement("indSemCST")]
        public IndicadorSimNF3e? indSemCST { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="indSemCST"/> deve ser serializado.</summary>
        public bool indSemCSTSpecified { get { return indSemCST.HasValue; } }

        /// <summary>#210 - PIS - Dados do PIS (opcional) (ver <see cref="PISNF3e"/>)</summary>
        [XmlElement("PIS")]
        public PISNF3e PIS { get; set; }

        /// <summary>#215 - PISEfet - Dados do PIS efetivo (opcional) (ver <see cref="PISEfet"/>)</summary>
        [XmlElement("PISEfet")]
        public PISEfet PISEfet { get; set; }

        /// <summary>#219 - COFINS - Dados da COFINS (opcional) (ver <see cref="COFINSNF3e"/>)</summary>
        [XmlElement("COFINS")]
        public COFINSNF3e COFINS { get; set; }

        /// <summary>#224 - COFINSEfet - Dados da COFINS efetiva (opcional) (ver <see cref="COFINSEfet"/>)</summary>
        [XmlElement("COFINSEfet")]
        public COFINSEfet COFINSEfet { get; set; }

        /// <summary>#228 - retTrib - Grupo de retenção de tributos federais (opcional) (ver <see cref="RetTribNF3e"/>)</summary>
        [XmlElement("retTrib")]
        public RetTribNF3e retTrib { get; set; }

        /// <summary>IBSCBS - Grupo de informações do IBS e CBS (TTribNF3e; opcional; NT 2025.001 v1.14a, seção 3) (ver <see cref="TribNF3e"/>)</summary>
        [XmlElement("IBSCBS")]
        public TribNF3e IBSCBS { get; set; }
    }
}
