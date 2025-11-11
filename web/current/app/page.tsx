"use client";

import { useState } from "react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Label } from "@/components/ui/label";
import { motion } from "framer-motion";
import { ShoppingCart } from "lucide-react";

export default function HomePage() {
  const [isRegister, setIsRegister] = useState(false);

  return (
    <div className="min-h-screen flex items-center justify-center bg-linear-to-br from-indigo-400 to-purple-600 p-6">
      <motion.div
        initial={{ opacity: 0, y: 30 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.5 }}
      >
        <Card className="w-[400px] shadow-2xl rounded-2xl">
          <CardHeader className="text-center">
            <div className="flex flex-col items-center gap-3">
              <ShoppingCart size={48} className="text-blue-600" />
              <CardTitle className="text-2xl font-bold text-slate-800">SuperMarket System</CardTitle>
              <CardDescription className="text-slate-500">
                Sistema de Gerenciamento MultiTenant
              </CardDescription>
            </div>
          </CardHeader>

          <CardContent>
            {!isRegister ? (
              <form className="space-y-4">
                <div>
                  <Label>Email</Label>
                  <Input type="email" placeholder="seu@email.com" required />
                </div>
                <div>
                  <Label>Senha</Label>
                  <Input type="password" placeholder="••••••••" required />
                </div>
                <div>
                  <Label>Tenant (opcional)</Label>
                  <Input type="text" placeholder="identificador-tenant" />
                </div>
                <div className="flex items-center space-x-2">
                  <input
                    id="rememberMe"
                    type="checkbox"
                    className="rounded border-gray-300 text-blue-600 focus:ring-blue-500"
                  />
                  <Label htmlFor="rememberMe">Lembrar-me</Label>
                </div>

                <Button type="submit" className="w-full bg-linear-to-r from-indigo-500 to-purple-600">
                  Entrar
                </Button>

                <p className="text-center text-sm text-gray-600">
                  Não tem conta?{" "}
                  <button
                    type="button"
                    onClick={() => setIsRegister(true)}
                    className="text-blue-600 hover:underline"
                  >
                    Criar nova conta
                  </button>
                </p>
              </form>
            ) : (
              <form className="space-y-4">
                <div className="grid grid-cols-2 gap-3">
                  <div>
                    <Label>Nome</Label>
                    <Input type="text" required />
                  </div>
                  <div>
                    <Label>Sobrenome</Label>
                    <Input type="text" required />
                  </div>
                </div>

                <div>
                  <Label>Email</Label>
                  <Input type="email" required />
                </div>
                <div>
                  <Label>Senha</Label>
                  <Input type="password" required minLength={6} />
                </div>
                <div>
                  <Label>Confirmar Senha</Label>
                  <Input type="password" required />
                </div>
                <div>
                  <Label>Tenant</Label>
                  <Input type="text" placeholder="identificador-tenant" />
                </div>

                <Button type="submit" className="w-full bg-linear-to-r from-indigo-500 to-purple-600">
                  Registrar
                </Button>

                <p className="text-center text-sm text-gray-600">
                  Já tem conta?{" "}
                  <button
                    type="button"
                    onClick={() => setIsRegister(false)}
                    className="text-blue-600 hover:underline"
                  >
                    Fazer login
                  </button>
                </p>
              </form>
            )}
          </CardContent>
        </Card>
      </motion.div>
    </div>
  );
}
