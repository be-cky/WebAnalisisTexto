import re
import json
from collections import Counter


test="hi hi hi hi bye &&&&bye $$$ 367584 p p p p p "


def analizar(textoPrueba):


    #(Asumo palabras como cadenas de texto separadas por espacio)
    #Calcular número de palabras
    numPalabras= len(textoPrueba.strip().split(" "))
    print(numPalabras)

    #Número total de caracteres, sin espacios
    numCaracteres=len(textoPrueba.replace(" ",""))
    print(numCaracteres)

    
    #Cinco palabras más frecuentes (no case sensitive)
    palabras= re.findall(r'\b\w+\b', textoPrueba.lower())
    frecuencias= Counter(palabras)
    masComunes= frecuencias.most_common(5)
    print(masComunes)

    #Conteo de letras total
    numLetrasTotal = len(re.sub(r'[^a-zA-Z ]', '', textoPrueba).replace(" ",""))
    print(numLetrasTotal)

   
    #Conteo de letras por letra
    resultado=' '.join(re.sub(r'[^a-zA-Z ]', '', textoPrueba).replace(" ",""))
    letras= re.findall(r'\b\w+\b', resultado)
    frecuenciasLetras= Counter(letras).most_common(None)
    print(frecuenciasLetras)
    

    #masComunes, numLetrasTotal, frecuenciasLetras ="necesario descubrir como importar modules", "necesario descubrir como importar modules", "necesario descubrir como importar modules"
   
    #Longitud media de las palabras
    palabras = textoPrueba.strip().split(" ")
    longitudes=palabras
    cnt=0

    for palabra in palabras:
        longitudes[cnt]=len(palabra)
        cnt+=1

    media = sum(longitudes)/cnt  
    print(media)

    
    #Construcción del json
    data=["Numero total de palabras:",
        "Numero total de caracteres (sin contar espacios):",
        "Las 5 palabras mas frecuentes (no case sensitive):",
        "Conteo de letras total:",
        "Conteo por letra:",
        "Longitud media de las palabras"]
    data2=[numPalabras, numCaracteres, masComunes, numLetrasTotal, frecuenciasLetras, media]

    #Construimos un diccionario
    outputData = {data[i]:data2[i] for i in range(len(data))}

    return outputData
    
    
analizar(test)   
    


