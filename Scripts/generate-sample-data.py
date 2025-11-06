import csv
import random
import os

def generate_perfume_data():
    # Base de données de parfums réalistes
    perfumes = [
        {"id": "690bb6152e1a3a1d7de290ac", "name": "J'adore", "brand": "Dior", "categories": ["floral", "fruite"]},
        {"id": "2", "name": "Sauvage", "brand": "Dior", "categories": ["boise", "epice"]},
        {"id": "3", "name": "Black Opium", "brand": "YSL", "categories": ["oriental", "gourmand"]},
        {"id": "4", "name": "Bleu de Chanel", "brand": "Chanel", "categories": ["boise", "aromatique"]},
        {"id": "5", "name": "La Vie Est Belle", "brand": "Lancome", "categories": ["floral", "gourmand"]},
        {"id": "6", "name": "Acqua di Gio", "brand": "Armani", "categories": ["aquatique", "aromatique"]},
        {"id": "7", "name": "Coco Mademoiselle", "brand": "Chanel", "categories": ["chypre", "floral"]}
    ]
    
    # Chemin du fichier de sortie
    output_path = os.path.join('..', 'Data', 'ratings-training.csv')
    
    print("GENERATION DES DONNEES DE RATINGS IA...")
    print("Dossier de sortie:", output_path)
    
    # Génération des ratings intelligents
    with open(output_path, 'w', newline='', encoding='utf-8') as file:
        writer = csv.writer(file)
        writer.writerow(['UserId', 'ParfumId', 'Note'])  # En-tête CSV
        
        ratings_count = 0
        
        # Création de 50 évaluations réalistes
        for i in range(50):
            user_id = random.randint(1, 20)  # 20 utilisateurs différents
            perfume = random.choice(perfumes)  # Parfum aléatoire
            
            # Logique métier : notes cohérentes avec les préférences simulées
            if "floral" in perfume["categories"] or "fruite" in perfume["categories"]:
                base_rating = random.uniform(3.5, 5.0)  # Notes hautes pour floral
            else:
                base_rating = random.uniform(2.0, 4.5)  # Notes variables pour autres
            
            # Ajout d'aléatoire pour rendre naturel
            rating = round(base_rating + random.uniform(-0.5, 0.5), 1)
            rating = max(1.0, min(5.0, rating))  # Borne entre 1.0 et 5.0
            
            writer.writerow([user_id, perfume["id"], rating])
            ratings_count += 1
            
            # Progress bar simple
            if (i + 1) % 10 == 0:
                print("   ", i + 1, "/50 ratings generes")
    
    print("DONNEES GENEREES AVEC SUCCES!")
    print("Total ratings:", ratings_count)
    print("Utilisateurs simules: 1-20")
    print("Parfums utilises:", len(perfumes))

if __name__ == "__main__":
    generate_perfume_data()