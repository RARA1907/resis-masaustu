<?php

$veri_yolu = mssql_pconnect('localhost,1433','sa','Resis_2025*.!') or die("Baglanti kurulamadi");
//$veri_yolu = mssql_pconnect('localhost','rss_kofteciramiz','F311790x') or die("Baglanti kurulamadi");
mssql_select_db('Resis' , $veri_yolu);

	if ( $_SERVER['HTTP_HOST'] != "localhost")
		@mssql_query("SET NAMES 'latin5'");

?>