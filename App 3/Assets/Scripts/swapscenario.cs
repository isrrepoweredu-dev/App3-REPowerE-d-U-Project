using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class swapscenario : MonoBehaviour
{
    public TextMeshProUGUI scenariodescription_sun;
    public TextMeshProUGUI hotweather;
    public TextMeshProUGUI scenariodescription_winter;
    public TextMeshProUGUI winterweather;

    // Start is called before the first frame update
    void Start()
    {
        switch (LanguageSwap.Current)
        {
            case "PT": scenariodescription_sun.text = "Em dias quentes, os preços da eletricidade aumentam frequentemente devido ao maior consumo para arrefecimento. Tenha em conta a disponibilidade de energia solar ao meio-dia e as tarifas por período horário ao programar eletrodomésticos e equipamentos."; break;
            case "ES": scenariodescription_sun.text = "En los días calurosos, los precios de la electricidad suelen aumentar debido a una mayor demanda de refrigeración. Tenga en cuenta la disponibilidad de energía solar al mediodía y las tarifas por franjas horarias al programar electrodomésticos y equipos."; break;
            case "DE": scenariodescription_sun.text = "An heißen Tagen steigen die Strompreise häufig aufgrund der erhöhten Nachfrage nach Kühlung. Berücksichtigen Sie die Verfügbarkeit von Solarenergie zur Mittagszeit sowie zeitabhängige Stromtarife, wenn Sie Haushaltsgeräte und Anlagen einplanen."; break;
            case "SK": scenariodescription_sun.text = "Počas horúcich dní ceny elektriny často stúpajú v dôsledku zvýšeného dopytu po chladení. Pri plánovaní používania spotrebičov a zariadení zohľadnite dostupnosť solárnej energie na poludnie a tarify podľa času spotreby."; break;
            default: scenariodescription_sun.text = "On hot days, electricity prices often rise due to increased cooling demand. Consider midday solar availability and time-of-use tariffs when scheduling appliances and equipment."; break;
        }

        switch (LanguageSwap.Current)
        {
            case "PT": scenariodescription_winter.text = "O tempo frio aumenta a procura de aquecimento, influenciando os preços da eletricidade. Tenha em conta as horas de luz solar e as variações tarifárias ao planear o funcionamento dos equipamentos domésticos."; break;
            case "ES": scenariodescription_winter.text = "El tiempo frío aumenta la demanda de calefacción, lo que influye en los precios de la electricidad. Tenga en cuenta las horas de luz diurna y las variaciones tarifarias al planificar el funcionamiento de los dispositivos domésticos."; break;
            case "DE": scenariodescription_winter.text = "Kaltes Wetter erhöht den Heizbedarf und beeinflusst dadurch die Strompreise. Berücksichtigen Sie die Tageslichtstunden und Tarifschwankungen, wenn Sie den Betrieb von Haushaltsgeräten planen."; break;
            case "SK": scenariodescription_winter.text = "Chladné počasie zvyšuje dopyt po vykurovaní, čo ovplyvňuje ceny elektriny. Pri plánovaní prevádzky domácich zariadení zohľadnite počet hodín denného svetla a zmeny taríf."; break;
            default: scenariodescription_winter.text = "Cold weather increases heating demand, impacting electricity prices. Take into account daylight hours and tariff variations when planning the operation of household devices."; break;
        }

        switch (LanguageSwap.Current)
        {
            case "PT": hotweather.text = "Dia de Verão Muito Quente"; break;
            case "ES": hotweather.text = "Día de Verano Muy Caluroso"; break;
            case "DE": hotweather.text = "Sehr heißer Sommertag"; break;
            case "SK": hotweather.text = "Veľmi horúci letný deň"; break;
            default: hotweather.text = "Very Hot Summer Day"; break;
        }

        switch (LanguageSwap.Current)
        {
            case "PT": winterweather.text = "Dia de Inverno com Baixas Temperaturas"; break;
            case "ES": winterweather.text = "Día de Invierno con Temperaturas Bajas"; break;
            case "DE": winterweather.text = "Wintertag mit niedrigen Temperaturen"; break;
            case "SK": winterweather.text = "Zimný deň s nízkymi teplotami"; break;
            default: winterweather.text = "Low Temperature Winter Day"; break;
        }
    }

   
}
