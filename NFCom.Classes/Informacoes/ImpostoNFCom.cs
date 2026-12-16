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
using NFCom.Classes.Tributacao;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#105 - imposto - Tributos incidentes no Produto ou Serviço (TImp).</summary>
    [Serializable]
    public class ImpostoNFCom
    {
        /// <summary>#106 - ICMS00 - Prestação sujeita à tributação normal do ICMS (choice ICMS00 | ICMS20 | ICMS40 | ICMS51 | ICMS90 | ICMSSN | gICMSPrevistoPagtoAntecip, alternativa a indSemCST) (ver <see cref="ICMS00"/>)</summary>
        [XmlElement("ICMS00")]
        public ICMS00 ICMS00 { get; set; }

        /// <summary>#114 - ICMS20 - Prestação sujeita à tributação com redução de BC do ICMS (choice dos grupos ICMS) (ver <see cref="ICMS20"/>)</summary>
        [XmlElement("ICMS20")]
        public ICMS20 ICMS20 { get; set; }

        /// <summary>#126 - ICMS40 - Tributação Isenta, Não tributada (choice dos grupos ICMS) (ver <see cref="ICMS40"/>)</summary>
        [XmlElement("ICMS40")]
        public ICMS40 ICMS40 { get; set; }

        /// <summary>#131 - ICMS51 - Tributação com Diferimento (choice dos grupos ICMS) (ver <see cref="ICMS51"/>)</summary>
        [XmlElement("ICMS51")]
        public ICMS51 ICMS51 { get; set; }

        /// <summary>#136 - ICMS90 - ICMS Outros (choice dos grupos ICMS) (ver <see cref="ICMS90"/>)</summary>
        [XmlElement("ICMS90")]
        public ICMS90 ICMS90 { get; set; }

        /// <summary>#142 - ICMSSN - Simples Nacional (choice dos grupos ICMS) (ver <see cref="ICMSSN"/>)</summary>
        [XmlElement("ICMSSN")]
        public ICMSSN ICMSSN { get; set; }

        /// <summary>gICMSPrevistoPagtoAntecip - Grupo utilizado exclusivamente na determinação da BC de IBS e CBS em cenários específicos de pagamento antecipado (choice dos grupos ICMS; NT 2026.004 v1.02, sem nº no MOC) (ver <see cref="GICMSPrevistoPagtoAntecip"/>)</summary>
        [XmlElement("gICMSPrevistoPagtoAntecip")]
        public GICMSPrevistoPagtoAntecip gICMSPrevistoPagtoAntecip { get; set; }

        /// <summary>#145 - ICMSUFDest - Informações do ICMS de partilha com a UF destinatária (0-n; somente junto com um dos grupos ICMS, nunca com indSemCST) (ver <see cref="ICMSUFDest"/>)</summary>
        [XmlElement("ICMSUFDest")]
        public List<ICMSUFDest> ICMSUFDest { get; set; }

        /// <summary>#154 - indSemCST - Sem Situação Tributária para o ICMS: itens sem relação com o ICMS (choice com os grupos ICMS; item não pode ter CFOP)</summary>
        [XmlElement("indSemCST")]
        public IndicadorSimNFCom? indSemCST { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="indSemCST"/> deve ser serializado.</summary>
        public bool indSemCSTSpecified { get { return indSemCST.HasValue; } }

        /// <summary>#155 - PIS - Dados do PIS (opcional) (ver <see cref="PIS"/>)</summary>
        [XmlElement("PIS")]
        public PIS PIS { get; set; }

        /// <summary>#160 - COFINS - Dados da COFINS (opcional) (ver <see cref="COFINS"/>)</summary>
        [XmlElement("COFINS")]
        public COFINS COFINS { get; set; }

        /// <summary>#165 - FUST - Dados do FUST (opcional) (ver <see cref="FUST"/>)</summary>
        [XmlElement("FUST")]
        public FUST FUST { get; set; }

        /// <summary>#169 - FUNTTEL - Dados do FUNTTEL (opcional) (ver <see cref="FUNTTEL"/>)</summary>
        [XmlElement("FUNTTEL")]
        public FUNTTEL FUNTTEL { get; set; }

        /// <summary>#173 - retTrib - Grupo de informações de retenção de tributos federais (opcional) (ver <see cref="RetTrib"/>)</summary>
        [XmlElement("retTrib")]
        public RetTrib retTrib { get; set; }

        /// <summary>IBSCBS - Grupo de informações do IBS e CBS (TTribNFCom; opcional; NT 2025.001 v1.14a seção 3 / NT 2026.002 v1.01a seção 5) (ver <see cref="TribNFCom"/>)</summary>
        [XmlElement("IBSCBS")]
        public TribNFCom IBSCBS { get; set; }
    }
}
