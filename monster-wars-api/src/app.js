import shopRoutes from './routes/shop.js';
import zoneRoutes from './routes/zones.js';
import express from 'express';
import helmet from 'helmet';
import cors from 'cors';
import { config } from './config.js';
import { notFoundHandler, errorHandler } from './middleware/error.js';
import authRoutes from './routes/auth.js';
import meRoutes from './routes/me.js';
import catalogRoutes from './routes/catalog.js';
import mapRoutes from './routes/maps.js';
import petRoutes from './routes/pets.js';
import inventoryRoutes from './routes/inventory.js';
import sessionRoutes from './routes/sessions.js';
import questRoutes from './routes/quests.js';
import achievementRoutes from './routes/achievements.js';
import bestiaryRoutes from './routes/bestiary.js';

export function createApp() {
  const app = express();
  app.disable('x-powered-by');
  // Prisma BigInt values (user IDs, pet IDs, session IDs, totals) are not JSON
  // serializable by default. Keep precision by exposing them as decimal strings.
  app.set('json replacer', (_key, value) => typeof value === 'bigint' ? value.toString() : value);
  app.use(helmet());
  app.use(cors({ origin: config.corsOrigin === '*' ? true : config.corsOrigin.split(',') }));
  app.use(express.json({ limit: '100kb' }));

  app.get('/health', (_req, res) => res.json({ status: 'ok', arena: 'ws-v1' }));

  app.use('/api/auth', authRoutes);
  app.use('/api/me', meRoutes);
  app.use('/api/catalog', catalogRoutes);
  app.use('/api/shop', shopRoutes);
  app.use('/api/zones', zoneRoutes);
  app.use('/api/maps', mapRoutes);
  app.use('/api/pets', petRoutes);
  app.use('/api/inventory', inventoryRoutes);
  app.use('/api/sessions', sessionRoutes);
  app.use('/api/quests', questRoutes);
  app.use('/api/achievements', achievementRoutes);
  app.use('/api/bestiary', bestiaryRoutes);

  app.use(notFoundHandler);
  app.use(errorHandler);
  return app;
}
