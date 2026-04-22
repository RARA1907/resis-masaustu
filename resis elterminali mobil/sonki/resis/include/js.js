//--------------------------------------------------------------
function zorunlu_para_sayimi(hedef,mesaj)
{
   if (hedef.value.length>0)
   {
     hedef=hedef.value;
     do
     hedef = hedef.replace(',','');
     while (hedef.indexOf(',',0)>-1);
     if (hedef==hedef*1) {i++;}else{uyari=uyari+"\n"+mesaj+" Sayý Olmalý";}
   }
   else
   {
   uyari=uyari+"\n"+mesaj+" Girmediniz";
   };
};
//--------------------------------------------------------------
function zorunlu_sayi(hedef, mesaj)
         {
         if (hedef.value.length==0)
         {
         uyari=uyari+"\n"+mesaj+" Girmediniz";
         }
         else
         {
          if (hedef.value==hedef.value*1 && hedef.value>0)
          {i++;}
          else
          {uyari=uyari+"\n"+mesaj+" Rakam Olmalý";}
         };
         };
//--------------------------------------------------------------
function tetik(son_nokta)
       {
       if (i==son_nokta)
       {
       i=0;
       uyari="--------HATA--------";
       document.form.submit();
       }
       else
       {
       alert (uyari);
       i=0;
       uyari="--------HATA--------";
       };
       };
//--------------------------------------------------------------
