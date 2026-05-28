package com.squirrel;

public class App {

    public String PhuongTrinhBac1(double a, double b) {
        if (a == 0 && b == 0) {
            return "Vo so nghiem";
        }

        if (a == 0 && b != 0) {
            return "Vo nghiem";
        }

        double x = -b / a;
        return "Nghiem x = " + x;
    }

    public static void main(String[] args) {
        App app = new App();

        System.out.println("Giai phuong trinh bac 1: ax + b = 0");
        System.out.println("2x + 4 = 0 => " + app.PhuongTrinhBac1(2, 4));
        System.out.println("0x + 0 = 0 => " + app.PhuongTrinhBac1(0, 0));
        System.out.println("0x + 5 = 0 => " + app.PhuongTrinhBac1(0, 5));
    }
}